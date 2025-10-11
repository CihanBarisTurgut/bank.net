using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Payments;
using Bank.Domain.Models.BankTransactions.Payments;

namespace Bank.Application.Profiles.BankTransactions.Payments;

public class PaymentProfile:Profile
{

    public PaymentProfile()
    {
        CreateMap<PaymentCreateDto, PaymentCreateModel>();
        CreateMap<PaymentResultModel,PaymentResponseDto>();
    }
}