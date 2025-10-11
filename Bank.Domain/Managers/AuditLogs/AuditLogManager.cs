using Bank.Domain.Entities.AuditLogs;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.AuditLogs;

public class AuditLogManager : DomainService<AuditLog>
{
    public AuditLogManager(IRepository<AuditLog> _repository)
        : base(_repository, "AuditLog not found")
    {
    }

    public async Task<IEnumerable<AuditLog>> GetAllLogsAsync()
    {
        return await base.GetListAsync(a => true);
    }
}