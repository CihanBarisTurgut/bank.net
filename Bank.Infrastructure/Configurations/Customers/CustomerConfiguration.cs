using Bank.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.Customers;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);


        builder.Property(c => c.RiskLimit)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(10000.00m);

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.TcNo)
            .HasMaxLength(11)
            .IsFixedLength()
            .IsRequired();

        builder.HasIndex(c => c.TcNo)
            .IsUnique();

        builder.Property(c => c.BirthDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(c => c.BirthPlace)
            .HasMaxLength(50)
            .IsRequired();

        // one-to-many ilişki: Bir StatusConfiguration'un birden fazla Customer'ı olabilir.
        builder.HasOne(c => c.Status)
            .WithMany(s => s.Customers)
            .HasForeignKey(c => c.StatusId);
    }
}