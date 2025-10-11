using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Events.BankTransactions.Transfers;

public class TransferCompletedEventHandler : INotificationHandler<TransferCompletedEvent>
{
    private readonly IRepository<Transaction> _transactionRepository;

    public TransferCompletedEventHandler(IRepository<Transaction> transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task Handle(TransferCompletedEvent notification, CancellationToken cancellationToken)
    {
        var senderTx = new Transaction
        {
            CardId = notification.SenderCardId, TransactionTypeId = 5, Amount = -notification.Amount,
            Description = $"Para transferi alıcı  | {notification.ReceiverIban} - {notification.Description} "
        };
        var receiverTx = new Transaction
        {
            CardId = notification.ReceiverCardId, TransactionTypeId = 5, Amount = notification.Amount,
            Description = $"Para transferi gönderen  | {notification.SenderIban} - {notification.Description}"
        };
        await _transactionRepository.CreateAsync(senderTx, cancellationToken);
        await _transactionRepository.CreateAsync(receiverTx, cancellationToken);
    }
}