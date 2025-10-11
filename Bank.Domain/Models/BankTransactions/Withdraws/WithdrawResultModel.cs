namespace Bank.Domain.Models.BankTransactions.Withdraws;

public class WithdrawResultModel : WithdrawBaseModel
{
    public decimal? OldBalance { get; set; }
    public decimal? NewBalance { get; set; }
}