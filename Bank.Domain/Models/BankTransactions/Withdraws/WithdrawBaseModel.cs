namespace Bank.Domain.Models.BankTransactions.Withdraws;

public class WithdrawBaseModel
{
    public int CardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}