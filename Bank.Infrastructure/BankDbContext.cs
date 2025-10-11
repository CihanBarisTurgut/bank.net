using System.Linq.Expressions;
using Bank.Domain.Common.Auditing;
using Microsoft.EntityFrameworkCore;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.AuditLogs;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Entities.Transactions;
using Bank.Domain.Entities.TransactionTypes;
using Bank.Infrastructure.Extensions;

namespace Bank.Infrastructure;

public class BankDbContext<TContext> : DbContext where TContext : DbContext
{
    public BankDbContext(DbContextOptions<TContext> options) : base(options)
    {
    }

    public DbSet<Card> Cards { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<CardType> CardTypes { get; set; }
    public DbSet<TransactionType> TransactionTypes { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TContext).Assembly);

        modelBuilder.UseSnakeCaseNaming();

        modelBuilder.Entity<OperationType>().ToTable("operation_types"); // manuel set
        modelBuilder.Entity<Status>().ToTable("statuses");

        modelBuilder.Seed();

        //global query filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var prop = Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                var compare = Expression.Equal(prop, Expression.Constant(false));
                var lambda = Expression.Lambda(compare, parameter);

                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(lambda);
            }
        }
    }
}