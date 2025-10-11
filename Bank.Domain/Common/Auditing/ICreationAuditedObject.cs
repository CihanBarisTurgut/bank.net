namespace Bank.Domain.Common.Auditing;

public interface ICreationAuditedObject<TKey> : IHasCreationTime, IMayHaveCreator<TKey>
{
}