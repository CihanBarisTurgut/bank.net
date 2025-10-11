using Bank.Domain.Entities.Accounts;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class AccountRepository<TContext> : EfRepository<Account, TContext>, IAccountRepository
    where TContext : DbContext
{
    public AccountRepository(TContext context) : base(context)
    {
    }
}