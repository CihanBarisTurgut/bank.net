using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class OperationTypeRepository<TContext> : EfRepository<OperationType, TContext>, IOperationTypeRepository
    where TContext : DbContext
{
    public OperationTypeRepository(TContext context) : base(context)
    {
    }
}