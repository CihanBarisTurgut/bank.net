using Bank.Domain.Entities.AuditLogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Configurations.AuditLogs;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.TableName)
            .IsRequired()
            .HasMaxLength(50);


        builder.Property(a => a.RecordId)
            .IsRequired();

        builder.Property(a => a.OldData)
            .HasColumnType("jsonb");

        builder.Property(a => a.NewData)
            .HasColumnType("jsonb");

        builder.Property(a => a.CreatedBy)
            .HasMaxLength(100)
            .HasDefaultValueSql("CURRENT_USER");


        // one-to-many ilişki: Bir Operation Type'ın birden fazla AuditLog'u vardır.
        builder.HasOne(a => a.OperationType)
            .WithMany(o => o.AuditLogs)
            .HasForeignKey(a => a.OperationTypeId);
    }
}