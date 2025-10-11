using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Entities.TransactionTypes;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Extensions;

public static class LookUpSeeders
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Status>().HasData(
            new Status { Id = 1, Name = "ACTIVE" },
            new Status { Id = 2, Name = "INACTIVE" },
            new Status { Id = 3, Name = "SUSPENDED" }
        );

        modelBuilder.Entity<OperationType>().HasData(
            new OperationType { Id = 1, Name = "INSERT" },
            new OperationType { Id = 2, Name = "UPDATE" },
            new OperationType { Id = 3, Name = "DELETE" }
        );

        modelBuilder.Entity<TransactionType>().HasData(
            new TransactionType { Id = 1, Name = "DEPOSIT" },
            new TransactionType { Id = 2, Name = "WITHDRAWAL" },
            new TransactionType { Id = 3, Name = "EXPENSE" },
            new TransactionType { Id = 4, Name = "PAYMENT" },
            new TransactionType { Id = 5, Name = "TRANSFER" }
        );

        modelBuilder.Entity<CardType>().HasData(
            new CardType { Id = 1, Name = "ACCOUNT", Description = "ACCOUNT_CARD" },
            new CardType { Id = 2, Name = "CREDIT", Description = "CREDIT_CARD" }
        );
    }
}