using Bank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure
{
    public class TestBankDbContext : BankDbContext<TestBankDbContext>
    {
        public TestBankDbContext(DbContextOptions<TestBankDbContext> options)
            : base(options)
        {
        }
    }
}