using Bank.Domain.Common;
using Bank.Domain.Entities.OperationTypes;

namespace Bank.Domain.Entities.AuditLogs;

public class AuditLog : FullAuditedEntity<int>
{
    public int OperationTypeId { get; set; }
    public string TableName { get; set; }
    public int RecordId { get; set; }
    public string OldData { get; set; }
    public string NewData { get; set; }
    public string CreatedBy { get; set; }

    public virtual OperationType OperationType { get; set; }

    public AuditLog(int OperationTypeId, string TableName, int RecordId, string OldData, string NewData,
        string CreatedBy)
    {
        this.OperationTypeId = OperationTypeId;
        this.TableName = TableName;
        this.RecordId = RecordId;
        this.OldData = OldData;
        this.NewData = NewData;
        this.CreatedBy = CreatedBy;
    }
}