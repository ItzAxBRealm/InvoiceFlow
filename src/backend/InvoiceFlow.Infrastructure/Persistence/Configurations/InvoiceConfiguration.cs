using InvoiceFlow.Domain.Entities;
using InvoiceFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceFlow.Infrastructure.Persistence.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.Property(i => i.OriginalFileName).HasMaxLength(260);
        builder.Property(i => i.BlobStoragePath).HasMaxLength(1024);
        builder.Property(i => i.InvoiceNumber).HasMaxLength(100);
        builder.Property(i => i.Currency).HasMaxLength(3).IsFixedLength();
        builder.Property(i => i.Subtotal).HasPrecision(18, 2);
        builder.Property(i => i.GstAmount).HasPrecision(18, 2);
        builder.Property(i => i.TotalAmount).HasPrecision(18, 2);
        builder.Property(i => i.RowVersion).IsRowVersion();

        builder.HasIndex(i => i.CompanyId);
        builder.HasIndex(i => new { i.CompanyId, i.SupplierId, i.InvoiceNumber })
            .IsUnique()
            .HasFilter($"[SupplierId] IS NOT NULL AND [InvoiceNumber] IS NOT NULL AND [Status] <> {(int)InvoiceStatus.Rejected}");

        builder.HasOne(i => i.Company)
            .WithMany(c => c.Invoices)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.Invoices)
            .HasForeignKey(i => i.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
