namespace Bank.Domain.Models.Cards;

public class CardCreateModel : CardBaseModel
{
    public int CustomerId { get; set; }
    public int? AccountId { get; set; }
}