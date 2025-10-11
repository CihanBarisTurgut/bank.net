using Bank.Domain.Entities.TransactionTypes;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class TransactionTypeRepository<TContext> : EfRepository<TransactionType, TContext>, ITransactionTypeRepository
    where TContext : DbContext
{
    public TransactionTypeRepository(TContext context) : base(context)
    {
    }
}