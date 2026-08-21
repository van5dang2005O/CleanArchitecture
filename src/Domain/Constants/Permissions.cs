namespace CleanArchitecture.Domain.Constants;

/// <summary>Well-known permission names shared between seeding (Infrastructure) and policy checks (WebApi).</summary>
public static class Permissions
{
    public const string ProductsRead = "products.read";
    public const string ProductsWrite = "products.write";

    public const string CustomersRead = "customers.read";
    public const string CustomersWrite = "customers.write";

    public const string OrdersRead = "orders.read";
    public const string OrdersWrite = "orders.write";

    public static readonly string[] All =
    {
        ProductsRead, ProductsWrite,
        CustomersRead, CustomersWrite,
        OrdersRead, OrdersWrite
    };
}
