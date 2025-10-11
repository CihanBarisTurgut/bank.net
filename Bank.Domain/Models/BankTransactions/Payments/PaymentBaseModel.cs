namespace Bank.Domain.Models.BankTransactions.Payments;

public class PaymentBaseModel
{
    public string SenderIban { get; set; }
    public int PaidCardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}