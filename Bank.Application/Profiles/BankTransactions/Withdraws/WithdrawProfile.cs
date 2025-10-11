using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;
using Bank.Domain.Models.BankTransactions.Withdraws;

namespace Bank.Application.Profiles.BankTransactions.Wiithdraw;

public class WithdrawProfile : Profile
{
    public WithdrawProfile()
    {
        CreateMap<WithdrawCreateDto, WithdrawCreateModel>();
        CreateMap<WithdrawResultModel, WithdrawResponseDto>();
    }
}