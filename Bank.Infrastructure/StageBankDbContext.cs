using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure;

public class StageBankDbContext : BankDbContext<StageBankDbContext>
{
    public StageBankDbContext(DbContextOptions<StageBankDbContext> options) : base(options)
    {
    }
}