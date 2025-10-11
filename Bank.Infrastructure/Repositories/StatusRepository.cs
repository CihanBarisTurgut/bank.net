using Bank.Domain.Entities.Statuses;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class StatusRepository<TContext> : EfRepository<Status, TContext>, IStatusRepository
    where TContext : DbContext
{
    public StatusRepository(TContext context) : base(context)
    {
    }
}