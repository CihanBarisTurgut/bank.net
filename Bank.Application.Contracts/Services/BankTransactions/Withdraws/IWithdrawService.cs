using Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;

namespace Bank.Application.Contracts.Services.BankTransactions.Withdraws;

public interface IWithdrawService
{
    Task<WithdrawResponseDto> Withdraw(WithdrawCreateDto input);
}