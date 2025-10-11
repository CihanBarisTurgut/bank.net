using Bank.Application.Contracts.Dtos.BankTransactions.Payments;

namespace Bank.Application.Contracts.Services.BankTransactions.Payments;

public interface IPaymentService
{
    Task<PaymentResponseDto> Payment(PaymentCreateDto input);
}