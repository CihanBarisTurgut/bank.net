namespace Bank.Domain.Models.BankTransactions.Transfers;

public class TransferBaseModel
{
    public string SenderIban { get; set; }
    public string ReceiverIban { get; set; }
    public decimal? Amount { get; set; }
    public string Description { get; set; }
}