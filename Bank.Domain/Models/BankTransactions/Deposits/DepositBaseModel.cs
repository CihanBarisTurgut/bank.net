namespace Bank.Domain.Models.BankTransactions;

public class DepositBaseModel
{
    public int CardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}