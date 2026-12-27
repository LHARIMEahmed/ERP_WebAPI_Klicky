using System;
using ERP_WebAPI.Domain.Entites.Sales;
using ERP_WebAPI.Domain.Enums.SalesEnums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesInvoiceConfiguration : IEntityTypeConfiguration<SalesInvoice>
{
    public void Configure(EntityTypeBuilder<SalesInvoice> builder)
    {
        builder.HasKey(i => i.Id);

        builder.HasAlternateKey(i => new { i.EntrepriseId, i.Id });

        builder.HasIndex(i => new { i.EntrepriseId, i.InvoiceNumber })
            .IsUnique();

        builder.HasIndex(i => new { i.EntrepriseId, i.InvoiceDate });

        builder.HasIndex(i => new { i.EntrepriseId, i.InvoiceDueDate });

        builder.HasIndex(i => new { i.EntrepriseId, i.CustomerId });

        builder.HasIndex(i => new { i.EntrepriseId, i.Status, i.PaymentStatus });

        builder.HasIndex(i => new { i.EntrepriseId, i.BranchId });

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.InvoiceDate)
            .IsRequired();

        builder.Property(i => i.Status)
            .IsRequired()
            .HasDefaultValue(SalesInvoiceStatus.Draft);

        builder.Property(i => i.PaymentStatus)
            .IsRequired()
            .HasDefaultValue(PaymentStatus.Unpaid);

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

        builder.Property(i => i.Notes)
            .HasMaxLength(1000);

        builder.HasOne(i => i.Customer)
            .WithMany(c => c.SalesInvoices)
            .HasForeignKey(i => new { i.EntrepriseId, i.CustomerId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.Lines)
            .WithOne(l => l.SalesInvoice)
            .HasForeignKey(l => l.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.Deliveries)
            .WithOne(d => d.SalesInvoice)
            .HasForeignKey(d => new { d.EntrepriseId, d.SalesInvoiceId })
            .HasPrincipalKey(i => new { i.EntrepriseId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.ReceiptAllocations)
            .WithOne(a => a.SalesInvoice)
            .HasForeignKey(a => a.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
