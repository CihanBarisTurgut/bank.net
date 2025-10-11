using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Expenses;
using Bank.Domain.Models.BankTransactions.Expenses;

namespace Bank.Application.Profiles.BankTransactions.Expenses;

public class ExpenseProfile : Profile
{
    public ExpenseProfile()
    {
        CreateMap<ExpenseCreateDto, ExpenseCreateModel>();
        CreateMap<ExpenseResultModel, ExpenseResponseDto>();
    }
}