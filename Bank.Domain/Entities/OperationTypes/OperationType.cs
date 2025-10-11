using Bank.Domain.Common;
using Bank.Domain.Common.Auditing;
using Bank.Domain.Entities.AuditLogs;

namespace Bank.Domain.Entities.OperationTypes;

public class OperationType : AuditedEntity<int>, ICreationAuditedObject<int>
{
    public string Name { get; set; }
    public int CreatorId { get; set; }
    public DateTime CreationTime { get; set; }
    public virtual ICollection<AuditLog> AuditLogs { get; set; }

    public OperationType(string name)
    {
        Name = name;
    }

    public OperationType()
    {
    }
}