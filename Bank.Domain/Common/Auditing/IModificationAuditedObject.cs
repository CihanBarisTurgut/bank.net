namespace Bank.Domain.Common.Auditing;

public interface IModificationAuditedObject<TKey> : IHasModificationTime
{
    TKey? LastModifierId { get; set; }
}