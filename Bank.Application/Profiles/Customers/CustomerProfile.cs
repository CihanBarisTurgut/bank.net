using AutoMapper;
using Bank.Application.Contracts.Dtos.Customers;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Models;

namespace Bank.Application.Profiles;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerResponseDto>();
        CreateMap<CustomerCreateDto, CustomerCreateModel>();

        CreateMap<CustomerUpdateDto, CustomerUpdateModel>();
        CreateMap<Customer, CustomerResponseDto>();
    }
}