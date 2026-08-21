using AutoMapper;
using AutoMapper.QueryableExtensions;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Products.Dtos;
using CleanArchitecture.Domain.Entities;
using MediatR;

namespace CleanArchitecture.Application.Products.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PaginatedList<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;
    private readonly CacheSettings _cacheSettings;

    public GetProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache, CacheSettings cacheSettings)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
        _cacheSettings = cacheSettings;
    }

    public async Task<PaginatedList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Products.List(request.PageNumber, request.PageSize, request.SortBy, request.SortDescending, request.SearchTerm)
            + $":active={request.IsActive?.ToString() ?? "any"}";

        var cached = await _cache.GetAsync<PaginatedList<ProductDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var query = _unitOfWork.Products.Query();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term));
        }

        if (request.IsActive.HasValue)
            query = query.Where(p => p.IsActive == request.IsActive.Value);

        query = (request.SortBy?.Trim().ToLowerInvariant()) switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "price" => request.SortDescending ? query.OrderByDescending(p => p.Price.Amount) : query.OrderBy(p => p.Price.Amount),
            "stock" => request.SortDescending ? query.OrderByDescending(p => p.StockQuantity) : query.OrderBy(p => p.StockQuantity),
            _ => request.SortDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
        };

        var projected = query.ProjectTo<ProductDto>(_mapper.ConfigurationProvider);

        var result = await PaginatedList<ProductDto>.CreateAsync(projected, request.PageNumber, request.PageSize, cancellationToken);

        await _cache.SetAsync(cacheKey, result, _cacheSettings.ProductsTtl, cancellationToken);

        return result;
    }
}
