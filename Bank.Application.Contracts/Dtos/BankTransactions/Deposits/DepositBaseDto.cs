namespace Bank.Application.Contracts.Dtos.BankTransactions;

public class DepositBaseDto
{
    public int CardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}