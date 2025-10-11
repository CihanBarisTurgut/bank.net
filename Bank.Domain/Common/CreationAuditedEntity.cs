using Bank.Domain.Common.Auditing;

namespace Bank.Domain.Common;

public abstract class CreationAuditedEntity<TKey> : BaseEntity<TKey>, ICreationAuditedObject<TKey>
{
    public DateTime CreationTime { get; set; }
    public TKey? CreatorId { get; set; }

    public CreationAuditedEntity()
    {
        CreationTime = DateTime.UtcNow;
    }
}