using Bank.Domain.Entities.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.Cards;

public class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CardNumber)
            .IsRequired()
            .HasMaxLength(16)
            .IsFixedLength();

        builder.HasIndex(c => c.CardNumber)
            .IsUnique();

        builder.Property(c => c.ExpiryMonth)
            .IsRequired();

        builder.Property(c => c.ExpiryYear)
            .IsRequired();

        builder.Property(c => c.Cvv)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(c => c.CreditCardLimit)
            .HasColumnType("decimal(13,3)")
            .IsRequired(false);


        builder.Property(c => c.CreditCardCurrentDebt)
            .HasColumnType("decimal(13,3)")
            .IsRequired(false);


        builder.Property(c => c.Balance)
            .HasDefaultValue(0m);


        // one-to-many ilişki: Bir Accounts'ın birden fazla Card'ı vardır.
        builder.HasOne(c => c.Account)
            .WithMany(a => a.Cards)
            .HasForeignKey(c => c.AccountId)
            .IsRequired(false);
        // AccountId nullable olduğu için

        // one-to-many ilişki: Bir CardTypes'ın birden fazla Card'ı vardır.
        builder.HasOne(c => c.CardType)
            .WithMany(t => t.Cards)
            .HasForeignKey(c => c.CardTypeId);

        // one-to-many ilişki: Bir Customer'ın birden fazla Card'ı vardır.
        builder.HasOne(c => c.Customer)
            .WithMany(cc => cc.Cards)
            .HasForeignKey(c => c.CustomerId);

        // one-to-many ilişki: Bir StatusConfiguration'un birden fazla Card'ı vardır.
        builder.HasOne(c => c.Status)
            .WithMany(s => s.Cards)
            .HasForeignKey(c => c.StatusId);
    }
}