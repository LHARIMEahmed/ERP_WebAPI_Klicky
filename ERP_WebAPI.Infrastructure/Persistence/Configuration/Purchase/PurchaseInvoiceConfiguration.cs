using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class PurchaseInvoiceConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
{
    public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
    {
        builder.HasKey(i => i.Id);

        builder.HasAlternateKey(i => new { i.EntrepriseId, i.Id });

        builder.HasIndex(i => new { i.EntrepriseId, i.InvoiceNumber })
            .IsUnique();

        builder.HasIndex(i => new { i.EntrepriseId, i.InvoiceDate });

        builder.HasIndex(i => new { i.EntrepriseId, i.DueDate });

        builder.HasIndex(i => new { i.EntrepriseId, i.SupplierId });

        builder.HasIndex(i => new { i.EntrepriseId, i.Status, i.PaymentStatus });

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Notes)
            .HasMaxLength(1000);

        builder.Property(i => i.InvoiceDate)
            .IsRequired();

        builder.Property(i => i.DueDate)
            .IsRequired();

        builder.Property(i => i.Status)
            .IsRequired();

        builder.Property(i => i.PaymentStatus)
            .IsRequired();

        builder.Property(i => i.SubTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.GrandTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.PaidAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.PurchaseInvoices)
            .HasForeignKey(i => new { i.EntrepriseId, i.SupplierId })
            .HasPrincipalKey(s => new { s.EntrepriseId, s.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Warehouse)
            .WithMany()
            .HasForeignKey(i => new { i.EntrepriseId, i.WarehouseId })
            .HasPrincipalKey(w => new { w.EntrepriseId, w.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.Lines)
            .WithOne(l => l.PurchaseInvoice)
            .HasForeignKey(l => l.PurchaseInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.PaymentAllocations)
            .WithOne(a => a.PurchaseInvoice)
            .HasForeignKey(a => a.PurchaseInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
