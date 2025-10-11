using MediatR;

namespace Bank.Domain.Events.BankTransactions.Withdraws;

public class WithdrawCompletedEvent : INotification
{
    public int WithdrawCardId { get; }
    public decimal Amount { get; }
    public string Description { get; }

    public WithdrawCompletedEvent(int withdrawCardId, decimal amount, string description)
    {
        WithdrawCardId = withdrawCardId;
        Amount = amount;
        Description = description;
    }
}