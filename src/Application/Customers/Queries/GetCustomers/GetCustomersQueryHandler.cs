using AutoMapper;
using AutoMapper.QueryableExtensions;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Customers.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Customers.Queries.GetCustomers;

public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, PaginatedList<CustomerDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;
    private readonly CacheSettings _cacheSettings;

    public GetCustomersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache, CacheSettings cacheSettings)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
        _cacheSettings = cacheSettings;
    }

    public async Task<PaginatedList<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Customers.List(request.PageNumber, request.PageSize, request.SortBy, request.SortDescending, request.SearchTerm);

        var cached = await _cache.GetAsync<PaginatedList<CustomerDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var query = _unitOfWork.Customers.Query();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(c => c.FullName.Contains(term) || c.Email.Value.Contains(term));
        }

        query = (request.SortBy?.Trim().ToLowerInvariant()) switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(c => c.FullName) : query.OrderBy(c => c.FullName),
            "email" => request.SortDescending ? query.OrderByDescending(c => c.Email.Value) : query.OrderBy(c => c.Email.Value),
            _ => request.SortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
        };

        var projected = query.ProjectTo<CustomerDto>(_mapper.ConfigurationProvider);

        var result = await PaginatedList<CustomerDto>.CreateAsync(projected, request.PageNumber, request.PageSize, cancellationToken);

        await _cache.SetAsync(cacheKey, result, _cacheSettings.CustomersTtl, cancellationToken);

        return result;
    }
}
