using Bank.Domain.Common.Auditing;

namespace Bank.Domain.Common;

public abstract class ModificationAuditedEntity<TKey> : BaseEntity<TKey>, IModificationAuditedObject<TKey>
{
    public DateTime CreationTime { get; set; }
    public TKey? CreatorId { get; set; }
    public DateTime? LastModificationTime { get; set; }
    public TKey? LastModifierId { get; set; }
}