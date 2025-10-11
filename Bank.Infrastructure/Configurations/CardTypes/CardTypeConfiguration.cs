using Bank.Domain.Entities.CardTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.CardTypes;

public class CardTypeConfiguration : IEntityTypeConfiguration<CardType>
{
    public void Configure(EntityTypeBuilder<CardType> builder)
    {
        builder.HasKey(ct => ct.Id);

        builder.Property(ct => ct.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(ct => ct.Name)
            .IsUnique();

        builder.Property(ct => ct.Description)
            .HasMaxLength(100);
    }
}