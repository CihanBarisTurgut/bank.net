using AutoMapper;
using Bank.Application.Contracts.Dtos.Accounts;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Models.Accounts;

namespace Bank.Application.Profiles.Accounts;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<Account, AccountResponseDto>() ;
        CreateMap<AccountCreateDto, AccountCreateModel>();
        
        CreateMap<AccountUpdateDto, AccountUpdateModel>();
        CreateMap<Account, AccountResponseDto>();

    }
}