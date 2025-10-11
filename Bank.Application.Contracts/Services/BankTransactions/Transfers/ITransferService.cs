using Bank.Application.Contracts.Dtos.BankTransactions.Transfers;

namespace Bank.Application.Contracts.Services.BankTransactions.Transfers;

public interface ITransferService
{
    Task<TransferResponseDto> Transfer(TransferCreateDto input);
}