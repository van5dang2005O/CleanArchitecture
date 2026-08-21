using AutoMapper;
using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Orders.Mappings;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.TotalAmount, opt => opt.MapFrom(s => s.TotalAmount.Amount))
            .ForMember(d => d.Currency, opt => opt.MapFrom(s => s.TotalAmount.Currency))
            .ForMember(d => d.Items, opt => opt.MapFrom(s => s.Items));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.UnitPrice, opt => opt.MapFrom(s => s.UnitPrice.Amount))
            .ForMember(d => d.LineTotal, opt => opt.MapFrom(s => s.LineTotal.Amount));
    }
}
