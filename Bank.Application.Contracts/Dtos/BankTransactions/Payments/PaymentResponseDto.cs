namespace Bank.Application.Contracts.Dtos.BankTransactions.Payments;

public class PaymentResponseDto : PaymentBaseDto
{
    public decimal? NewSenderBalance { get; set; }
    public decimal? NewPaidCardBalance { get; set; }
    public decimal? OldSenderBalance { get; set; }
    public decimal? OldPaidCardBalance { get; set; }
}