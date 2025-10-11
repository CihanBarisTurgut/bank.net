namespace Bank.Application.Contracts.Dtos.BankTransactions.Expenses;

public class ExpenseBaseDto
{
    public int CardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}