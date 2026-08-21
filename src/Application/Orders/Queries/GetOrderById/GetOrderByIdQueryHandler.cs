using AutoMapper;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Entities;
using MediatR;

namespace CleanArchitecture.Application.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;
    private readonly CacheSettings _cacheSettings;

    public GetOrderByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache, CacheSettings cacheSettings)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
        _cacheSettings = cacheSettings;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Orders.ById(request.Id);

        var cached = await _cache.GetAsync<OrderDto>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var order = await _unitOfWork.Orders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), request.Id);

        var dto = _mapper.Map<OrderDto>(order);

        await _cache.SetAsync(cacheKey, dto, _cacheSettings.OrdersTtl, cancellationToken);

        return dto;
    }
}
