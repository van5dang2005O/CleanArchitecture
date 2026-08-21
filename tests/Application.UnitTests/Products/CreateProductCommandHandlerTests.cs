using System.Linq.Expressions;
using AutoMapper;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Products.Commands.CreateProduct;
using CleanArchitecture.Application.Products.Dtos;
using CleanArchitecture.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace CleanArchitecture.Application.UnitTests.Products;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IRepository<Product>> _productRepositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepositoryMock.Object);
        _handler = new CreateProductCommandHandler(_unitOfWorkMock.Object, _mapperMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task Handle_WithUniqueSku_CreatesProductAndReturnsSuccess()
    {
        _productRepositoryMock
            .Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock.Setup(m => m.Map<ProductDto>(It.IsAny<Product>())).Returns(new ProductDto { Name = "Mouse" });

        var command = new CreateProductCommand
        {
            Name = "Mouse",
            Sku = "SKU-1",
            Price = 10m,
            Currency = "USD",
            StockQuantity = 5
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value!.Name.Should().Be("Mouse");
        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _cacheMock.Verify(c => c.RemoveByPrefixAsync(CacheKeys.Products.Prefix, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithDuplicateSku_ReturnsFailureWithoutPersisting()
    {
        _productRepositoryMock
            .Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = new CreateProductCommand
        {
            Name = "Mouse",
            Sku = "SKU-1",
            Price = 10m,
            Currency = "USD",
            StockQuantity = 5
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.Contains("SKU-1"));
        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
