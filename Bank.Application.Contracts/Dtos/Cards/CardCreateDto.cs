namespace Bank.Application.Contracts.Dtos.Cards;

public class CardCreateDto : CardBaseDto
{
    public int CustomerId { get; set; }
    public int? AccountId { get; set; }
    public int CardTypeId { get; set; }
}