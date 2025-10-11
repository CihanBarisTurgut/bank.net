namespace Bank.Domain.Models.BankTransactions.Transfers;

public class TransferResultModel : TransferBaseModel
{
    public decimal? NewSenderBalance { get; set; }
    public decimal? NewReceiverBalance { get; set; }
    public decimal? OldSenderBalance { get; set; }
    public decimal? OldReceiverBalance { get; set; }
}