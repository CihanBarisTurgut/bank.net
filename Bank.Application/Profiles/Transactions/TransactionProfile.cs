using AutoMapper;
using Bank.Application.Contracts.Dtos.Transactions;
using Bank.Domain.Entities.Transactions;

namespace Bank.Application.Profiles.Transactions;

public class TransactionProfile : Profile
{
    public TransactionProfile()
    {
        CreateMap<Transaction, TransactionResponseDto>();
    }
}