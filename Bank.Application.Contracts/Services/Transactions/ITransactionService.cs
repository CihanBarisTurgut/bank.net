using Bank.Application.Contracts.Dtos.Transactions;

namespace Bank.Application.Contracts.Services.Transactions;

public interface ITransactionService
{
    Task<IEnumerable<TransactionResponseDto>> GetListAsync();
}