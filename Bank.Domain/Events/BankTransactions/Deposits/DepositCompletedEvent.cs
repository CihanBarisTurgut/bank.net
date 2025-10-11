using MediatR;

namespace Bank.Domain.Events.BankTransactions.Deposits;

public class DepositCompletedEvent : INotification
{
    public int DepositCardId { get; }
    public decimal Amount { get; }
    public string Description { get; }

    public DepositCompletedEvent(int depositCardId, decimal amount, string description)
    {
        DepositCardId = depositCardId;
        Amount = amount;
        Description = description;
    }
}