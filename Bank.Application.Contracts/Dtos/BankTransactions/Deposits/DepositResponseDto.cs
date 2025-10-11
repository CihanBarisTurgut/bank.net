namespace Bank.Application.Contracts.Dtos.BankTransactions;

public class DepositResponseDto : DepositBaseDto
{
    public decimal OldBalance { get; set; }
    public decimal NewBalance { get; set; }
}