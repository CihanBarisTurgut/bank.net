namespace Bank.Application.Contracts.Dtos.AuditLogs;

public class AuditLogResponseDto
{
    public int Id { get; set; }
    public string TableName { get; set; }
    public int RecordId { get; set; }
    public string OldData { get; set; }
    public string NewData { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreationTime { get; set; }
    public string OperationTypeName { get; set; }
}