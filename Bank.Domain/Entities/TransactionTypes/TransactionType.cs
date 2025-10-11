using Bank.Domain.Common;
using Bank.Domain.Common.Auditing;
using Transaction = Bank.Domain.Entities.Transactions.Transaction;

namespace Bank.Domain.Entities.TransactionTypes;

public class TransactionType : AuditedEntity<int>, ICreationAuditedObject<int>
{
    public string Name { get; set; }

    public int CreatorId { get; set; }
    public DateTime CreationTime { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; }

    public TransactionType(string name)
    {
        Name = name;
    }

    public TransactionType()
    {
    }
}