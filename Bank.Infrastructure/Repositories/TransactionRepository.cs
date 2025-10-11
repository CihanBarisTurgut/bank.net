using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class TransactionRepository<TContext> : EfRepository<Transaction, TContext>, ITransactionRepository
    where TContext : DbContext
{
    public TransactionRepository(TContext context) : base(context)
    {
    }
}