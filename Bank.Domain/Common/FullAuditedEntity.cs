using Bank.Domain.Common.Auditing;

namespace Bank.Domain.Common;

public abstract class FullAuditedEntity<TKey> : AuditedEntity<TKey>, IFullAuditedObject<TKey>
{
    public DateTime? LastModificationTime { get; set; }
    public TKey? LastModifierId { get; set; }
    public DateTime CreationTime { get; set; }
    public TKey? CreatorId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletionTime { get; set; }
    public TKey? DeleterId { get; set; }
}