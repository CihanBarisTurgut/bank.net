using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions;
using Bank.Domain.Models.BankTransactions;

namespace Bank.Application.Profiles.BankTransactions.Deposits;

public class DepositProfile : Profile
{
    public DepositProfile()
    {
        CreateMap<DepositCreateDto, DepositCreateModel>();
        CreateMap<DepositResultModel, DepositResponseDto>();
    }
}