using System;
using ERP_WebAPI.Domain.Entites.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesDeliveryLineConfiguration : IEntityTypeConfiguration<SalesDeliveryLine>
{
    public void Configure(EntityTypeBuilder<SalesDeliveryLine> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasIndex(l => l.SalesDeliveryId);

        builder.HasIndex(l => l.SalesInvoiceLineId);

        builder.HasIndex(l => l.ProductId);

        builder.HasIndex(l => l.UnitId);

        builder.Property(l => l.Quantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(l => l.Notes)
            .HasMaxLength(500);

        builder.HasOne(l => l.SalesDelivery)
            .WithMany(d => d.Lines)
            .HasForeignKey(l => l.SalesDeliveryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.SalesInvoiceLine)
            .WithMany()
            .HasForeignKey(l => l.SalesInvoiceLineId)
            .OnDelete(DeleteBehavior.Restrict);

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
