using AutoMapper;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Products.Dtos;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.ValueObjects;
using MediatR;

namespace CleanArchitecture.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;

    public CreateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();
        var skuExists = await _unitOfWork.Products.AnyAsync(p => p.Sku == normalizedSku, cancellationToken);
        if (skuExists)
            return Result<ProductDto>.Failure($"A product with SKU '{request.Sku}' already exists.");

        var product = Product.Create(
            request.Name,
            request.Sku,
            request.Description,
            Money.Create(request.Price, request.Currency),
            request.StockQuantity);

        _unitOfWork.Products.Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByPrefixAsync(CacheKeys.Products.Prefix, cancellationToken);

        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
    }
}
