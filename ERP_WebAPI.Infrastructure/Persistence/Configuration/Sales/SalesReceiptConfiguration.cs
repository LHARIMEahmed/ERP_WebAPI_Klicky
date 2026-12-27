using System;
using ERP_WebAPI.Domain.Entites.Sales;
using ERP_WebAPI.Domain.Enums.SalesEnums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesReceiptConfiguration : IEntityTypeConfiguration<SalesReceipt>
{
    public void Configure(EntityTypeBuilder<SalesReceipt> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasAlternateKey(r => new { r.EntrepriseId, r.Id });

        builder.HasIndex(r => new { r.EntrepriseId, r.ReceiptNumber })
            .IsUnique();

        builder.HasIndex(r => new { r.EntrepriseId, r.ReceiptDate });

        builder.HasIndex(r => new { r.EntrepriseId, r.CustomerId });

        builder.HasIndex(r => new { r.EntrepriseId, r.Status });

        builder.HasIndex(r => new { r.EntrepriseId, r.BranchId });

        builder.Property(r => r.ReceiptNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.ReceiptDate)
            .IsRequired();

        builder.Property(r => r.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.PaymentMethod)
            .HasMaxLength(50);

        builder.Property(r => r.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(r => r.Status)
            .IsRequired()
            .HasDefaultValue(SalesReceiptsStatus.Draft);

        builder.Property(r => r.Notes)
            .HasMaxLength(1000);

        builder.HasOne(r => r.Customer)
            .WithMany(c => c.SalesReceipts)
            .HasForeignKey(r => new { r.EntrepriseId, r.CustomerId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Allocations)
            .WithOne(a => a.SalesReceipt)
            .HasForeignKey(a => a.SalesReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
