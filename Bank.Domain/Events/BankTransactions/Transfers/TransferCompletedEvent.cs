using MediatR;

namespace Bank.Domain.Events.BankTransactions.Transfers;

public class TransferCompletedEvent : INotification
{
    public int SenderCardId;
    public int ReceiverCardId;
    public string SenderIban { get; }
    public string ReceiverIban { get; }
    public decimal Amount { get; }
    public string Description { get; }

    public TransferCompletedEvent(int senderCardId, int receiverCardId, string senderIban, string receiverIban,
        decimal amount, string description)
    {
        SenderCardId = senderCardId;
        ReceiverCardId = receiverCardId;
        SenderIban = senderIban;
        ReceiverIban = receiverIban;
        Amount = amount;
        Description = description;
    }
}