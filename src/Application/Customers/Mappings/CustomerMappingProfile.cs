using AutoMapper;
using CleanArchitecture.Application.Customers.Dtos;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Customers.Mappings;

public class CustomerMappingProfile : Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<Customer, CustomerDto>()
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Email.Value));
    }
}
