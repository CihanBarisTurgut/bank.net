using Bank.Domain.Entities.AuditLogs;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories
{
    public class AuditLogRepository<TContext> : EfRepository<AuditLog, TContext>, IAuditLogRepository
        where TContext : DbContext
    {
        public AuditLogRepository(TContext context) : base(context)
        {
        }
    }
}