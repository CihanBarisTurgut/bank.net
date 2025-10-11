using Bank.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.Transactions;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasColumnType("decimal(13,3)");

        builder.Property(t => t.Description)
            .HasMaxLength(100);


        // one-to-many ilişki: Bir TransactionTypes'ın birden fazla Transactions'ı vardır.
        builder.HasOne(t => t.TransactionType)
            .WithMany(tt => tt.Transactions)
            .HasForeignKey(t => t.TransactionTypeId);


        // one-to-many ilişki: Bir Cards'ın birden fazla Transactions'ı vardır.
        builder.HasOne(t => t.Card)
            .WithMany(c => c.Transactions)
            .HasForeignKey(c => c.CardId);
    }
}