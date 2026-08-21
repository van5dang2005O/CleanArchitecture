using CleanArchitecture.Application.Common.Auth;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Infrastructure.Authorization;
using CleanArchitecture.Infrastructure.Caching;
using CleanArchitecture.Infrastructure.Identity;
using CleanArchitecture.Infrastructure.Messaging;
using CleanArchitecture.Infrastructure.Persistence;
using CleanArchitecture.Infrastructure.Persistence.Repositories;
using CleanArchitecture.Infrastructure.Services;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CleanArchitecture.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence, caching, identity/JWT and authorization services. Shared by
    /// both WebApi and Worker; messaging is registered separately via AddMessaging so each
    /// host can configure its own set of MassTransit consumers.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Bound lazily (from a factory, not a value captured at registration time) so that
        // configuration sources added after AddInfrastructure() runs - such as the in-memory
        // overrides WebApplicationFactory injects for integration tests - are still honored.
        // Reading `configuration` eagerly here would silently freeze in whatever value was
        // present the instant this method executed, ignoring anything layered on afterwards.
        services.AddSingleton(sp =>
            sp.GetRequiredService<IConfiguration>().GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings());

        services.AddSingleton(sp =>
            sp.GetRequiredService<IConfiguration>().GetSection(CacheSettings.SectionName).Get<CacheSettings>() ?? new CacheSettings());

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var redisConnectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("Redis") ?? "localhost:6379";
            var options = ConfigurationOptions.Parse(redisConnectionString);
            // Retry in the background instead of throwing if Redis is not yet reachable
            // the instant this singleton is first resolved (e.g. right after container start).
            options.AbortOnConnectFail = false;
            options.ConnectRetry = 5;
            options.ConnectTimeout = 15000;
            options.SyncTimeout = 15000;
            options.AsyncTimeout = 15000;
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddStackExchangeRedisCache(options =>
            options.Configuration = configuration.GetConnectionString("Redis") ?? "localhost:6379");

        services.AddHttpContextAccessor();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTime, DateTimeService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }

    /// <summary>
    /// Configures the MassTransit/RabbitMQ bus. Pass <paramref name="configureConsumers"/>
    /// to register a host's consumers (the Worker does; WebApi, a publisher only, does not).
    /// Retries three times with a 5s interval before the message is moved to the transport's
    /// default error (dead-letter) queue.
    /// </summary>
    public static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator>? configureConsumers = null)
    {
        services.AddMassTransit(x =>
        {
            configureConsumers?.Invoke(x);

            x.SetKebabCaseEndpointNameFormatter();

            x.UsingRabbitMq((context, cfg) =>
            {
                var port = ushort.TryParse(configuration["RabbitMq:Port"], out var parsedPort) ? parsedPort : (ushort)5672;

                cfg.Host(configuration["RabbitMq:Host"] ?? "localhost", port, "/", h =>
                {
                    h.Username(configuration["RabbitMq:Username"] ?? "guest");
                    h.Password(configuration["RabbitMq:Password"] ?? "guest");
                });

                cfg.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(5)));

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IMessagePublisher, MassTransitMessagePublisher>();

        return services;
    }
}
