using AutoMapper;
using Bank.Application.Contracts.Dtos.AuditLogs;
using Bank.Application.Contracts.Services.AuditLogs;
using Bank.Domain.Entities.AuditLogs;
using Bank.Domain.Managers.AuditLogs;

namespace Bank.Application.Services.AuditLogs
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IMapper _objectMapper;
        private readonly AuditLogManager _auditLogManager;

        public AuditLogService(IMapper objectMapper, AuditLogManager auditLogManager)
        {
            _objectMapper = objectMapper;
            _auditLogManager = auditLogManager;
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetAllLogsAsync()
        {
            var logs = await _auditLogManager.GetAllLogsAsync();
            var listedLogs = _objectMapper.Map<IEnumerable<AuditLog>, IEnumerable<AuditLogResponseDto>>(logs);
            return listedLogs;
        }
    }
}