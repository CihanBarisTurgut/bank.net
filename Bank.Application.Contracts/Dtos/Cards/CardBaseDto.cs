namespace Bank.Application.Contracts.Dtos.Cards;

public class CardBaseDto
{
    public int StatusId { get; set; }
    public string CardNumber { get; set; }
    public short ExpiryMonth { get; set; }
    public short ExpiryYear { get; set; }
    public string Cvv { get; set; }
    public decimal? CreditCardLimit { get; set; }
    public decimal? CreditCardCurrentDebt { get; set; }
    public decimal? Balance { get; set; }
}