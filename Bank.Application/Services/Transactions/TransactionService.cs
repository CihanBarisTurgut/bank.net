using AutoMapper;
using Bank.Application.Contracts.Dtos.Transactions;
using Bank.Application.Contracts.Services.Transactions;
using Bank.Domain.Entities.Transactions;
using Bank.Domain.Managers.Transactions;

namespace Bank.Application.Services.Transactions;

public class TransactionService : ITransactionService
{
    private readonly IMapper _objectMapper;
    private readonly TransactionManager _transactionManager;

    public TransactionService(IMapper objectMapper, TransactionManager transactionManager)
    {
        _objectMapper = objectMapper;
        _transactionManager = transactionManager;
    }

    public async Task<IEnumerable<TransactionResponseDto>> GetListAsync()
    {
        var transactions = await _transactionManager.GetListAsync(c => true);
        var listedData = _objectMapper.Map<IEnumerable<Transaction>, IEnumerable<TransactionResponseDto>>(transactions);
        return listedData;
    }
}