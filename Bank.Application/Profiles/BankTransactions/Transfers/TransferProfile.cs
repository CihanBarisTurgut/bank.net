using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Transfers;
using Bank.Domain.Models.BankTransactions.Transfers;

namespace Bank.Application.Profiles.BankTransactions.Transfers;

public class TransferProfile : Profile
{
    public TransferProfile()
    {
        CreateMap<TransferCreateDto, TransferCreateModel>();
        CreateMap<TransferResultModel, TransferResponseDto>();
    }
}