namespace Bank.Domain.Models.BankTransactions.Expenses;

public class ExpenseBaseModel
{
    public int CardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}