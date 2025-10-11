namespace Bank.Application.Contracts.Dtos.BankTransactions.Payments;

public class PaymentBaseDto
{
    public string SenderIban { get; set; }
    public int PaidCardId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
}