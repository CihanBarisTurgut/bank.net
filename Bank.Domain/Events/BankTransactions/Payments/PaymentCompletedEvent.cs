using MediatR;

namespace Bank.Domain.Events.BankTransactions.Payments;

public class PaymentCompletedEvent : INotification
{
    public int SenderId { get; }
    public string SenderIban { get; }
    public int PaidCardId { get; }
    public decimal Amount { get; }
    public string Description { get; }

    public PaymentCompletedEvent(int senderId, string senderIban, int paidCardId, decimal amount, string description)
    {
        SenderIban = senderIban;
        SenderId = senderId;
        PaidCardId = paidCardId;
        Amount = amount;
        Description = description;
    }
}