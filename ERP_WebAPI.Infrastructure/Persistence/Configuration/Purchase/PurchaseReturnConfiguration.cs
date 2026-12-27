using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class PurchaseReturnConfiguration : IEntityTypeConfiguration<PurchaseReturn>
{
    public void Configure(EntityTypeBuilder<PurchaseReturn> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasAlternateKey(r => new { r.EntrepriseId, r.Id });

        builder.HasIndex(r => new { r.EntrepriseId, r.ReturnNumber })
            .IsUnique();

        builder.HasIndex(r => new { r.EntrepriseId, r.ReturnDate });

        builder.HasIndex(r => new { r.EntrepriseId, r.SupplierId });

        builder.HasIndex(r => new { r.EntrepriseId, r.Status });

        builder.HasIndex(r => new { r.EntrepriseId, r.PurchaseInvoiceId });

        builder.Property(r => r.ReturnNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.ReturnDate)
            .IsRequired();

        builder.Property(r => r.Status)
            .IsRequired();

        builder.Property(r => r.SubTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.GrandTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.Reason)
            .HasMaxLength(1000);

        builder.HasOne(r => r.Supplier)
            .WithMany(s => s.PurchaseReturns)
            .HasForeignKey(r => new { r.EntrepriseId, r.SupplierId })
            .HasPrincipalKey(s => new { s.EntrepriseId, s.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Warehouse)
            .WithMany()
            .HasForeignKey(r => new { r.EntrepriseId, r.WarehouseId })
            .HasPrincipalKey(w => new { w.EntrepriseId, w.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.PurchaseInvoice)
            .WithMany()
            .HasForeignKey(r => new { r.EntrepriseId, r.PurchaseInvoiceId })
            .HasPrincipalKey(i => new { i.EntrepriseId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Lines)
            .WithOne(l => l.PurchaseReturn)
            .HasForeignKey(l => l.PurchaseReturnId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}