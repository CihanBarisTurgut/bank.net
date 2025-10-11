namespace Bank.Domain.Models.BankTransactions.Expenses;

public class ExpenseResultModel : ExpenseBaseModel
{
    public decimal? OldBalance { get; set; }
    public decimal? NewBalance { get; set; }
}