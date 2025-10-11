namespace Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;

public class WithdrawBaseDto
{
    public int CardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}