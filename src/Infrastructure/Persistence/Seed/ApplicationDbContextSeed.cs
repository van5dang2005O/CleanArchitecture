using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Constants;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds the reference data (permissions/roles) and demo accounts/products needed to
/// exercise the API immediately after the Development database is created. Runs directly
/// against the DbContext rather than through UnitOfWork, since bootstrap data does not
/// need domain-event dispatch.
/// </summary>
public static class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher passwordHasher, CancellationToken cancellationToken = default)
    {
        await SeedPermissionsAsync(context, cancellationToken);
        await SeedRolesAsync(context, cancellationToken);
        await SeedUsersAsync(context, passwordHasher, cancellationToken);
        await SeedProductsAsync(context, cancellationToken);
    }

    private static async Task SeedPermissionsAsync(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Permissions.AnyAsync(cancellationToken))
            return;

        var permissions = Permissions.All.Select(name => Permission.Create(name)).ToList();
        await context.Permissions.AddRangeAsync(permissions, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedRolesAsync(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Roles.AnyAsync(cancellationToken))
            return;

        var allPermissions = await context.Permissions.ToListAsync(cancellationToken);
        Guid PermissionId(string name) => allPermissions.First(p => p.Name == name).Id;

        var admin = Role.Create(Roles.Admin, "Full access to all resources.");
        foreach (var permission in allPermissions)
            admin.GrantPermission(permission.Id);

        var manager = Role.Create(Roles.Manager, "Manages products, customers and orders.");
        foreach (var name in new[]
                 {
                     Permissions.ProductsRead, Permissions.ProductsWrite,
                     Permissions.CustomersRead, Permissions.CustomersWrite,
                     Permissions.OrdersRead, Permissions.OrdersWrite
                 })
            manager.GrantPermission(PermissionId(name));

        var customer = Role.Create(Roles.Customer, "Can browse products and view own orders.");
        foreach (var name in new[] { Permissions.ProductsRead, Permissions.OrdersRead })
            customer.GrantPermission(PermissionId(name));

        Stamp(admin, manager, customer);
        await context.Roles.AddRangeAsync(new[] { admin, manager, customer }, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedUsersAsync(ApplicationDbContext context, IPasswordHasher passwordHasher, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(cancellationToken))
            return;

        var adminRole = await context.Roles.FirstAsync(r => r.Name == Roles.Admin, cancellationToken);
        var managerRole = await context.Roles.FirstAsync(r => r.Name == Roles.Manager, cancellationToken);
        var customerRole = await context.Roles.FirstAsync(r => r.Name == Roles.Customer, cancellationToken);

        var adminUser = User.Create("admin", Email.Create("admin@example.com"), passwordHasher.Hash("Admin@123"));
        adminUser.AssignRole(adminRole.Id);

        var managerUser = User.Create("manager", Email.Create("manager@example.com"), passwordHasher.Hash("Manager@123"));
        managerUser.AssignRole(managerRole.Id);

        var customerUser = User.Create("customer", Email.Create("customer@example.com"), passwordHasher.Hash("Customer@123"));
        customerUser.AssignRole(customerRole.Id);

        Stamp(adminUser, managerUser, customerUser);
        await context.Users.AddRangeAsync(new[] { adminUser, managerUser, customerUser }, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedProductsAsync(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Products.AnyAsync(cancellationToken))
            return;

        var products = new[]
        {
            Product.Create("Wireless Mouse", "SKU-0001", "Ergonomic wireless mouse.", Money.Create(19.99m, "USD"), 100),
            Product.Create("Mechanical Keyboard", "SKU-0002", "RGB backlit mechanical keyboard.", Money.Create(59.99m, "USD"), 50),
            Product.Create("27-inch 4K Monitor", "SKU-0003", "27-inch UHD monitor with USB-C.", Money.Create(299.99m, "USD"), 25),
            Product.Create("USB-C Docking Station", "SKU-0004", "11-in-1 USB-C hub and dock.", Money.Create(89.99m, "USD"), 40)
        };

        Stamp(products);
        await context.Products.AddRangeAsync(products, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Seeding bypasses UnitOfWork (no domain events to dispatch), so CreatedAt would
    /// otherwise be left at its CLR default instead of reflecting when the row was seeded.
    /// </summary>
    private static void Stamp(params AuditableEntity[] entities)
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var entity in entities)
        {
            entity.CreatedAt = now;
            entity.CreatedBy = "seed";
        }
    }
}
