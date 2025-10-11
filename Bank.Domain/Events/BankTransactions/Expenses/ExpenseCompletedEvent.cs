using MediatR;

namespace Bank.Domain.Events.BankTransactions.Expenses;

public class ExpenseCompletedEvent : INotification
{
    public int ExpenseId { get; }
    public decimal Amount { get; }
    public string Description { get; }


    public ExpenseCompletedEvent(int expenseId, decimal amount, string description)
    {
        ExpenseId = expenseId;
        Amount = amount;
        Description = description;
    }
}