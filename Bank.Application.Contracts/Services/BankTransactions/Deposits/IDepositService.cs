using Bank.Application.Contracts.Dtos.BankTransactions;

namespace Bank.Application.Contracts.Services.BankTransactions;

public interface IDepositService
{
    Task<DepositResponseDto> Deposit(DepositCreateDto input);
}