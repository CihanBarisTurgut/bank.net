namespace Bank.Domain.Models.BankTransactions;

public class DepositResultModel : DepositBaseModel
{
    public decimal? OldBalance { get; set; }
    public decimal? NewBalance { get; set; }
}