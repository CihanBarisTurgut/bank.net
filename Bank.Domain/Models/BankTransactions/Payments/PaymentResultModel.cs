namespace Bank.Domain.Models.BankTransactions.Payments;

public class PaymentResultModel : PaymentBaseModel
{
    public decimal? NewSenderBalance { get; set; }
    public decimal? NewPaidCardBalance { get; set; }
    public decimal? OldSenderBalance { get; set; }
    public decimal? OldPaidCardBalance { get; set; }
}