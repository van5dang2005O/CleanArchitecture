# CleanArchitecture — Order Management

A production-ready fullstack scaffold for an order-management domain (Product, Customer,
Order/OrderItem), built with .NET 9 (Clean Architecture, CQRS/MediatR, EF Core 9, Redis,
RabbitMQ/MassTransit) and a React 18 + Vite + TypeScript admin frontend, all wired together
with Docker Compose.

Every layer in this repository has been built and exercised for real: the full backend
solution compiles with `TreatWarningsAsErrors` on, 11 unit tests and 4 integration tests
(run against real MSSQL/Redis/RabbitMQ containers via Testcontainers) pass, and the
frontend's TypeScript build succeeds.

## 1. Architecture at a glance

```
src/
  Domain/          Entities, value objects (Email, Money), domain events, Result pattern.
                    No project references, no EF/framework attributes.
  Application/      CQRS commands/queries + MediatR handlers, FluentValidation validators,
                    AutoMapper profiles, interfaces (IRepository<T>, IUnitOfWork,
                    ICacheService, IMessagePublisher, IJwtTokenService...). References
                    only Domain.
  Infrastructure/   EF Core DbContext + IEntityTypeConfiguration<T>, Repository/UnitOfWork,
                    RedisCacheService, MassTransit publisher, JWT + BCrypt, permission-based
                    authorization. References Application.
  WebApi/           Thin controllers (call MediatR only), auth, Swagger, health checks,
                    global exception -> ProblemDetails middleware, correlation IDs.
  Worker/           Background service consuming OrderCreatedIntegrationEvent from RabbitMQ.

tests/
  Application.UnitTests/   Handler + validator tests (Moq, FluentAssertions).
  Integration.Tests/       Full API tests via WebApplicationFactory + Testcontainers
                            (MSSQL, Redis, RabbitMQ).

frontend/            React 18 + Vite + TypeScript, feature-based structure, TanStack Query,
                      Zustand, React Hook Form + Zod, Tailwind + hand-rolled shadcn-style
                      UI primitives.
```

Dependency direction always points inward toward `Domain`. Business-rule failures (e.g.
"insufficient stock", "duplicate SKU") flow back as `Result`/`Result<T>`; exceptions
(`NotFoundException`, `DomainException`, `ValidationException`) are reserved for the truly
exceptional and are translated by `ExceptionHandlingMiddleware` into RFC 7807
`ProblemDetails` responses.

### Auth & authorization

- Register/login hash passwords with BCrypt.
- JWT access tokens (HS256, 15 min default) + opaque refresh tokens (7 days default) stored
  in Redis, with rotation (each refresh revokes the old token and issues a new pair) and
  explicit revoke (`POST /api/auth/revoke`, used on logout).
- Role (`Role`, `UserRole`) and permission (`Permission`, `RolePermission`) entities are
  seeded on startup; endpoints are protected with dynamic `[Authorize(Policy =
  "Permission:products.write")]`-style policies resolved by a custom
  `IAuthorizationPolicyProvider`/`AuthorizationHandler`.

### Caching & messaging

- Cache-aside reads for Products/Customers/Orders list & by-id queries, with a
  `{feature}:{operation}:{args}` key convention (`Application/Common/Caching/CacheKeys.cs`)
  and configurable TTLs (`Cache__*` settings). Every write command invalidates the relevant
  prefix.
- `OrderCreatedDomainEvent` (raised by `Order.Create`) is translated into
  `OrderCreatedIntegrationEvent` and published to RabbitMQ via MassTransit after the
  transaction commits. The Worker consumes it, logs a simulated confirmation email, and
  writes an `AuditLog` row. MassTransit's retry policy (3 attempts, 5s apart) plus its
  built-in transport error queue give you retry + dead-lettering without extra RabbitMQ
  topology to hand-wire.

## 2. Quick start (Docker)

```bash
cp .env.example .env
# edit .env - at minimum set a real JWT_SECRET (>= 32 chars)

docker compose up --build
```

This single command (which auto-merges `docker-compose.override.yml`) starts SQL Server,
Redis, RabbitMQ, the API (with `dotnet watch` hot reload), the Worker, and the frontend
(Vite dev server) - all with healthchecks, so the API only starts once its dependencies
report healthy.

First boot takes a few minutes: SQL Server's own initialization is the slow part (expect
30-90s before its healthcheck goes green), and the API image needs to restore NuGet
packages once.

Once everything is healthy:

| Service | URL |
|---|---|
| Frontend | http://localhost (or `WEB_PORT` from `.env`; dev override serves on :5173) |
| API + Swagger | http://localhost:8080/swagger |
| Health check | http://localhost:8080/health |
| RabbitMQ management | http://localhost:15672 (user/pass from `.env`) |

EF Core migrations and reference-data seeding run automatically on startup because
`ASPNETCORE_ENVIRONMENT=Development` by default (see `Program.cs`) - no manual migration
step needed for this scaffold.

### Seeded accounts

| Username | Password | Role |
|---|---|---|
| `admin` | `Admin@123` | Admin (all permissions) |
| `manager` | `Manager@123` | Manager (products/customers/orders read+write) |
| `customer` | `Customer@123` | Customer (products read, orders read) |

A handful of demo products are seeded too.

### Running without hot reload (closer to a real deploy)

```bash
docker compose -f docker-compose.yml up --build
```

This skips `docker-compose.override.yml`, building the production multi-stage images
(SDK build stage -> `aspnet`/`nginx-unprivileged` runtime, non-root user) instead of
mounting your local source tree.

## 3. Running locally without Docker

Requires the **.NET 9 SDK** (`global.json` pins `9.0.100`), **Node.js 20+**, and running
instances of SQL Server, Redis and RabbitMQ (the quickest way to get those three without
running the whole stack is `docker compose up sqlserver redis rabbitmq`).

```bash
# Backend
dotnet restore
dotnet run --project src/WebApi
dotnet run --project src/Worker   # separate terminal

# Frontend
cd frontend
cp .env.example .env
npm install
npm run dev
```

## 4. Tests

```bash
# Unit tests (no external dependencies)
dotnet test tests/Application.UnitTests

# Integration tests - spins up real MSSQL/Redis/RabbitMQ containers via Testcontainers,
# so the Docker daemon must be running
dotnet test tests/Integration.Tests
```

## 5. Troubleshooting

**`docker compose up` hangs with `sqlserver` unhealthy for a long time.**
Normal on first run - SQL Server's own first-boot initialization can take 30-90s before it
starts accepting connections. The healthcheck retries for ~130s (`start_period` + retries
x interval) before giving up; if it's still unhealthy after that, check
`docker compose logs sqlserver` for a real startup error (most often an SA password that
doesn't meet SQL Server's complexity rules - it needs upper+lowercase, a digit, and a
symbol).

**API fails at startup with a JWT-related error, or tokens don't validate.**
`JWT_SECRET` in `.env` must be at least 32 characters (HS256 requires it). The default
placeholder in `.env.example` is long enough; if you replaced it with something shorter,
lengthen it.

**RabbitMQ `ACCESS_REFUSED - Login was refused` between containers.**
Don't set `RABBITMQ_USER=guest` for Docker use. RabbitMQ hard-restricts the literal
`guest` account to loopback (localhost) connections only, and containers talking to each
other over the compose network are *not* loopback from RabbitMQ's point of view - the
default `.env.example` values already use a non-`guest` username for exactly this reason.

**Port already in use (`1433`, `6379`, `5672`, `8080`, `80`...).**
Something else on your machine is already bound to that port. Change the corresponding
`*_PORT` variable in `.env` and re-run `docker compose up`.

**`docker compose up` (dev/hot-reload mode) fails to build or `dotnet watch` errors about
mismatched assets.**
The dev override bind-mounts your local source tree over `/src` inside the container,
including any `bin/`/`obj/` folders already built on your host. If you've run `dotnet
build` locally, those folders can contain host-OS-specific artifacts that confuse the
container's build. Fix: `find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +`
then re-run `docker compose up --build`.

**Frontend can't reach the API / CORS errors in the browser console.**
Make sure `VITE_API_URL` (frontend `.env`, or the `VITE_API_URL` build arg in
`docker-compose.yml`) matches the API's actually-exposed port/host, and that it's included
in the API's `Cors:AllowedOrigins` (set from `WEB_PORT` automatically in
`docker-compose.yml`).

**Integration tests fail with a container/Docker-related error.**
`tests/Integration.Tests` needs a running Docker daemon (Testcontainers pulls and starts
real MSSQL/Redis/RabbitMQ containers per test run). Make sure Docker Desktop (or your
Docker host) is running before `dotnet test tests/Integration.Tests`.

**`dotnet` commands fail with an SDK-resolution error outside Docker.**
`global.json` pins the SDK to `9.0.100` (`rollForward: latestFeature`). Install the .NET 9
SDK, or run everything through `docker compose` instead.

## 6. Configuration reference

All runtime configuration is environment-variable driven (see `.env.example`); locally
(outside Docker) the same keys live in `src/WebApi/appsettings.json` /
`src/Worker/appsettings.json` using ASP.NET Core's `Section__Key` convention
(`Jwt__Secret`, `RabbitMq__Host`, `Cache__ProductsTtlSeconds`, ...).
