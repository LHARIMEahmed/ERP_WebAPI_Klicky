using System;
using ERP_WebAPI.Domain.Entites.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesInvoiceLineConfiguration : IEntityTypeConfiguration<SalesInvoiceLine>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceLine> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasIndex(l => l.SalesInvoiceId);

        builder.HasIndex(l => l.ProductId);

        builder.HasIndex(l => l.UnitId);

        builder.Property(l => l.Quantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(l => l.UnitPrice)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(l => l.DiscountPercent)
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(l => l.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(l => l.TaxPercent)
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(l => l.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(l => l.LineTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(l => l.DeliveredQuantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(l => l.Notes)
            .HasMaxLength(500);

        builder.HasOne(l => l.SalesInvoice)
            .WithMany(i => i.Lines)
            .HasForeignKey(l => l.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Product)
            .WithMany()
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Unit)
            .WithMany()
            .HasForeignKey(l => l.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
