using Bank.Domain.Common;
using Bank.Domain.Common.Auditing;
using Bank.Domain.Entities.Cards;

namespace Bank.Domain.Entities.CardTypes;

public class CardType : AuditedEntity<int>, ICreationAuditedObject<int>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int CreatorId { get; set; }
    public DateTime CreationTime { get; set; }
    public virtual ICollection<Card> Cards { get; set; }

    public CardType(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public CardType()
    {
    }
}