using CleanArchitecture.Application.Products.Commands.CreateProduct;
using FluentAssertions;
using Xunit;

namespace CleanArchitecture.Application.UnitTests.Products;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_HasNoErrors()
    {
        var command = new CreateProductCommand
        {
            Name = "Mouse",
            Sku = "SKU-1",
            Price = 10m,
            Currency = "USD",
            StockQuantity = 5
        };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "SKU-1", 10, "USD", 5)]
    [InlineData("Mouse", "", 10, "USD", 5)]
    [InlineData("Mouse", "SKU-1", -1, "USD", 5)]
    [InlineData("Mouse", "SKU-1", 10, "", 5)]
    [InlineData("Mouse", "SKU-1", 10, "USD", -1)]
    public void Validate_WithInvalidCommand_HasErrors(string name, string sku, decimal price, string currency, int stock)
    {
        var command = new CreateProductCommand
        {
            Name = name,
            Sku = sku,
            Price = price,
            Currency = currency,
            StockQuantity = stock
        };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
