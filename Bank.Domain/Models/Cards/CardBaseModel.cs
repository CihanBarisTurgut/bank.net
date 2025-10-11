namespace Bank.Domain.Models.Cards;

public class CardBaseModel
{
    public int CardTypeId { get; set; }
    public int StatusId { get; set; }

    public string CardNumber { get; set; }
    public short ExpiryMonth { get; set; }
    public short ExpiryYear { get; set; }
    public string Cvv { get; set; }
    public decimal? CreditCardLimit { get; set; }
    public decimal? CreditCardCurrentDebt { get; set; }
    public decimal? Balance { get; set; }

    public DateTime? LastModificationTime { get; set; }
    public int LastModifierId { get; set; }
    public DateTime CreationTime { get; set; }
    public int CreatorId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletionTime { get; set; }
    public int DeleterId { get; set; }
}