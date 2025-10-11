namespace Bank.Application.Contracts.Dtos.BankTransactions.Transfers;

public class TransferBaseDto
{
    public string SenderIban { get; set; }
    public string ReceiverIban { get; set; }
    public decimal? Amount { get; set; }
    public string Description { get; set; }
}