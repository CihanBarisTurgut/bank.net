using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Events.BankTransactions.Expenses;

public class ExpenseCompletedEventHandler : INotificationHandler<ExpenseCompletedEvent>
{
    private readonly IRepository<Transaction> _transactionRepository;

    public ExpenseCompletedEventHandler(IRepository<Transaction> transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task Handle(ExpenseCompletedEvent notification, CancellationToken cancellationToken)
    {
        var expenseTx = new Transaction
        {
            CardId = notification.ExpenseId, TransactionTypeId = 3, Amount = -notification.Amount,
            Description =
                $"Harcama yapıldı | Harcama yapılan kart  | {notification.ExpenseId}  - {notification.Description} "
        };

        await _transactionRepository.CreateAsync(expenseTx, cancellationToken);
    }
}