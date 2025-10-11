namespace Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;

public class WithdrawResponseDto : WithdrawBaseDto
{
    public decimal? OldBalance { get; set; }
    public decimal? NewBalance { get; set; }
}