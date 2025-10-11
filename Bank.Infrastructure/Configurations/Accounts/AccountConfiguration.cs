using Bank.Domain.Entities.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.Accounts;

public class AccountConfiguration : IEntityTypeConfiguration<Account>

{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);


        builder.Property(a => a.Iban)
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired();

        builder.Property(a => a.Name)
            .HasMaxLength(50)
            .IsRequired();


        // one-to-many ilişki: Bir Customers'ın birden fazla Account'ı olabilir.
        builder.HasOne(a => a.Customer)
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.CustomerId);

        // one-to-many ilişki: Bir StatusConfiguration'un birden fazla Account'ı olabilir.
        builder.HasOne(a => a.Status)
            .WithMany(s => s.Accounts)
            .HasForeignKey(a => a.StatusId);
    }
}