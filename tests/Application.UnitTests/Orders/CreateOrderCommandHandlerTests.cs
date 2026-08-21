using AutoMapper;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Orders.Commands.CreateOrder;
using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace CleanArchitecture.Application.UnitTests.Orders;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IRepository<Customer>> _customerRepositoryMock = new();
    private readonly Mock<IRepository<Product>> _productRepositoryMock = new();
    private readonly Mock<IRepository<Order>> _orderRepositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _unitOfWorkMock.Setup(u => u.Customers).Returns(_customerRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Orders).Returns(_orderRepositoryMock.Object);
        _handler = new CreateOrderCommandHandler(_unitOfWorkMock.Object, _mapperMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task Handle_WithSufficientStock_CreatesOrderAndDeductsStock()
    {
        var customer = Customer.Create("John Doe", Email.Create("john@example.com"), null, null);
        var product = Product.Create("Mouse", "SKU-1", null, Money.Create(10m, "USD"), 5);

        _customerRepositoryMock.Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _productRepositoryMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _mapperMock.Setup(m => m.Map<OrderDto>(It.IsAny<Order>())).Returns(new OrderDto());

        var command = new CreateOrderCommand
        {
            CustomerId = customer.Id,
            Currency = "USD",
            Items = new List<CreateOrderItemRequest> { new() { ProductId = product.Id, Quantity = 2 } }
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        product.StockQuantity.Should().Be(3);
        _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInsufficientStock_ReturnsFailureWithoutPersisting()
    {
        var customer = Customer.Create("John Doe", Email.Create("john@example.com"), null, null);
        var product = Product.Create("Mouse", "SKU-1", null, Money.Create(10m, "USD"), 1);

        _customerRepositoryMock.Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _productRepositoryMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var command = new CreateOrderCommand
        {
            CustomerId = customer.Id,
            Currency = "USD",
            Items = new List<CreateOrderItemRequest> { new() { ProductId = product.Id, Quantity = 5 } }
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        product.StockQuantity.Should().Be(1);
        _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithMismatchedCurrency_ReturnsFailureWithoutAdjustingStock()
    {
        var customer = Customer.Create("John Doe", Email.Create("john@example.com"), null, null);
        var product = Product.Create("Mouse", "SKU-1", null, Money.Create(10m, "USD"), 5);

        _customerRepositoryMock.Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _productRepositoryMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var command = new CreateOrderCommand
        {
            CustomerId = customer.Id,
            Currency = "VND",
            Items = new List<CreateOrderItemRequest> { new() { ProductId = product.Id, Quantity = 1 } }
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        product.StockQuantity.Should().Be(5);
        _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithUnknownCustomer_ReturnsFailure()
    {
        _customerRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Customer?)null);

        var command = new CreateOrderCommand
        {
            CustomerId = Guid.NewGuid(),
            Currency = "USD",
            Items = new List<CreateOrderItemRequest> { new() { ProductId = Guid.NewGuid(), Quantity = 1 } }
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
    }
}
