namespace Bank.Application.Contracts.Dtos.Transactions;

public class TransactionResponseDto
{
    public int Id { get; set; }

    public int CardId { get; set; }
    public int TransactionTypeId { get; set; }

    public string Description { get; set; }
    public decimal Amount { get; set; }
}