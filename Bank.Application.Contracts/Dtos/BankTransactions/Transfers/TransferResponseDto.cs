namespace Bank.Application.Contracts.Dtos.BankTransactions.Transfers;

public class TransferResponseDto : TransferBaseDto
{
    public decimal? NewSenderBalance { get; set; }
    public decimal? NewReceiverBalance { get; set; }
    public decimal? OldSenderBalance { get; set; }
    public decimal? OldReceiverBalance { get; set; }
}