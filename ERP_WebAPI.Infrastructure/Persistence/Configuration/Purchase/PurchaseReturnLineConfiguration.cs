using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class PurchaseReturnLineConfiguration : IEntityTypeConfiguration<PurchaseReturnLine>
{
    public void Configure(EntityTypeBuilder<PurchaseReturnLine> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasIndex(l => l.PurchaseReturnId);

        builder.HasIndex(l => l.ProductId);

        builder.HasIndex(l => l.UnitId);

        builder.Property(l => l.ConversionRate)
            .HasPrecision(18, 6)
            .HasDefaultValue(1.0000m)
            .IsRequired();

        builder.Property(l => l.Quantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(l => l.UnitPrice)
            .HasPrecision(18, 4)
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

        builder.Property(l => l.Notes)
            .HasMaxLength(500);

        builder.HasOne(l => l.PurchaseReturn)
            .WithMany(r => r.Lines)
            .HasForeignKey(l => l.PurchaseReturnId)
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
