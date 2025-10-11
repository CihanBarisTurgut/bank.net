using Bank.Domain.Entities.TransactionTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.TransactionTypes;

public class TransactionTypeConfiguration : IEntityTypeConfiguration<TransactionType>
{
    public void Configure(EntityTypeBuilder<TransactionType> builder)
    {
        builder.HasKey(tt => tt.Id);

        builder.Property(tt => tt.Name)
            .HasMaxLength(50)
            .IsRequired();
    }
}