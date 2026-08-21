using AutoMapper;
using AutoMapper.QueryableExtensions;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Orders.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Orders.Queries.GetOrders;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, PaginatedList<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;
    private readonly CacheSettings _cacheSettings;

    public GetOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache, CacheSettings cacheSettings)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
        _cacheSettings = cacheSettings;
    }

    public async Task<PaginatedList<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Orders.List(request.PageNumber, request.PageSize, request.SortBy, request.SortDescending, request.SearchTerm, request.CustomerId)
            + $":status={request.Status?.ToString() ?? "any"}";

        var cached = await _cache.GetAsync<PaginatedList<OrderDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var query = _unitOfWork.Orders.Query();

        if (request.CustomerId.HasValue)
            query = query.Where(o => o.CustomerId == request.CustomerId.Value);

        if (request.Status.HasValue)
            query = query.Where(o => o.Status == request.Status.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(o => o.OrderNumber.Contains(term));
        }

        query = (request.SortBy?.Trim().ToLowerInvariant()) switch
        {
            "ordernumber" => request.SortDescending ? query.OrderByDescending(o => o.OrderNumber) : query.OrderBy(o => o.OrderNumber),
            "total" => request.SortDescending ? query.OrderByDescending(o => o.TotalAmount.Amount) : query.OrderBy(o => o.TotalAmount.Amount),
            _ => request.SortDescending ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
        };

        var projected = query.ProjectTo<OrderDto>(_mapper.ConfigurationProvider);

        var result = await PaginatedList<OrderDto>.CreateAsync(projected, request.PageNumber, request.PageSize, cancellationToken);

        await _cache.SetAsync(cacheKey, result, _cacheSettings.OrdersTtl, cancellationToken);

        return result;
    }
}
