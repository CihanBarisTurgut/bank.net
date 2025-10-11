using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Events.BankTransactions.Withdraws;

public class WithdrawCompletedEventHandler : INotificationHandler<WithdrawCompletedEvent>
{
    private readonly IRepository<Transaction> _transactionRepository;

    public WithdrawCompletedEventHandler(IRepository<Transaction> transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task Handle(WithdrawCompletedEvent notification, CancellationToken cancellationToken)
    {
        var withdrawTx = new Transaction
        {
            CardId = notification.WithdrawCardId, TransactionTypeId = 2, Amount = -notification.Amount,
            Description = $"Para çekildi | Para çekilen kart  | {notification.Amount} - {notification.Description} "
        };

        await _transactionRepository.CreateAsync(withdrawTx, cancellationToken);
    }
}