using AutoMapper;
using CleanArchitecture.Application.Products.Dtos;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Products.Mappings;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Price, opt => opt.MapFrom(s => s.Price.Amount))
            .ForMember(d => d.Currency, opt => opt.MapFrom(s => s.Price.Currency));
    }
}
