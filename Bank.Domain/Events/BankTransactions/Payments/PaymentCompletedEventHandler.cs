using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Events.BankTransactions.Payments;

public class PaymentCompletedEventHandler : INotificationHandler<PaymentCompletedEvent>
{
    private readonly IRepository<Transaction> _transactionRepository;

    public PaymentCompletedEventHandler(IRepository<Transaction> transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task Handle(PaymentCompletedEvent notification, CancellationToken cancellationToken)
    {
        var senderTx = new Transaction
        {
            CardId = notification.SenderId, TransactionTypeId = 4, Amount = -notification.Amount,
            Description =
                $"Kredi kartı borç ödemesi | Borcu ödenen kart  | {notification.PaidCardId}  - {notification.Description} "
        };
        var paidTx = new Transaction
        {
            CardId = notification.PaidCardId, TransactionTypeId = 4, Amount = +notification.Amount,
            Description =
                $"Kredi kartı borç ödemesi | Borcu ödeyen hesap  | {notification.SenderIban} - {notification.Description} "
        };

        await _transactionRepository.CreateAsync(senderTx, cancellationToken);
        await _transactionRepository.CreateAsync(paidTx, cancellationToken);
    }
}