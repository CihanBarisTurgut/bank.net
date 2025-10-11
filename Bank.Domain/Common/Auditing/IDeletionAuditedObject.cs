namespace Bank.Domain.Common.Auditing;

public interface IDeletionAuditedObject<TKey> : IHasDeletionTime
{
    TKey? DeleterId { get; set; }
}