namespace Bank.Domain.Common.Auditing;

public interface IFullAuditedObject<TKey> : ICreationAuditedObject<TKey>, IModificationAuditedObject<TKey>,
    IDeletionAuditedObject<TKey>
{
}