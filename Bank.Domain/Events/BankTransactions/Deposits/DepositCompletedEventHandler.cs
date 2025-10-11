using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Events.BankTransactions.Deposits;

public class DepositCompletedEventHandler : INotificationHandler<DepositCompletedEvent>
{
    private readonly IRepository<Transaction> _transactionRepository;

    public DepositCompletedEventHandler(IRepository<Transaction> transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task Handle(DepositCompletedEvent notification, CancellationToken cancellationToken)
    {
        var depositTx = new Transaction
        {
            CardId = notification.DepositCardId, TransactionTypeId = 1, Amount = notification.Amount,
            Description =
                $"Hesaba para yatırıldı | Para yatırılan kart  | {notification.DepositCardId} - {notification.Description} "
        };

        await _transactionRepository.CreateAsync(depositTx, cancellationToken);
    }
}