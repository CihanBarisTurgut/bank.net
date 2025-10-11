using Bank.Application.Contracts.Dtos.AuditLogs;

namespace Bank.Application.Contracts.Services.AuditLogs;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogResponseDto>> GetAllLogsAsync();
}