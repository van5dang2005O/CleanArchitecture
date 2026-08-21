using AutoMapper;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Entities;
using MediatR;

namespace CleanArchitecture.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<Result<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
            return Result<OrderDto>.Failure("Customer not found.");

        var order = Order.Create(request.CustomerId, request.Currency);

        foreach (var item in request.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
                return Result<OrderDto>.Failure($"Product '{item.ProductId}' not found.");

            if (!product.IsActive)
                return Result<OrderDto>.Failure($"Product '{product.Name}' is not available.");

            if (product.Price.Currency != request.Currency)
                return Result<OrderDto>.Failure(
                    $"Product '{product.Name}' is priced in {product.Price.Currency}, which does not match the order currency {request.Currency}.");

            var stockResult = product.AdjustStock(-item.Quantity);
            if (!stockResult.Succeeded)
                return Result<OrderDto>.Failure(stockResult.Errors);

            var addItemResult = order.AddItem(product.Id, product.Name, product.Price, item.Quantity);
            if (!addItemResult.Succeeded)
                return Result<OrderDto>.Failure(addItemResult.Errors);

            _unitOfWork.Products.Update(product);
        }

        var confirmResult = order.Confirm();
        if (!confirmResult.Succeeded)
            return Result<OrderDto>.Failure(confirmResult.Errors);

        _unitOfWork.Orders.Add(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByPrefixAsync(CacheKeys.Orders.Prefix, cancellationToken);
        await _cache.RemoveByPrefixAsync(CacheKeys.Products.Prefix, cancellationToken);

        return Result<OrderDto>.Success(_mapper.Map<OrderDto>(order));
    }
}
