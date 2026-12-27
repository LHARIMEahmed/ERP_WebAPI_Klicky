using System;
using ERP_WebAPI.Domain.Entites.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Inventory;

public class InventoryDocumentLineConfiguration : IEntityTypeConfiguration<InventoryDocumentLine>
{
    public void Configure(EntityTypeBuilder<InventoryDocumentLine> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasIndex(l => l.InventoryDocumentId);

        builder.HasIndex(l => l.ProductId);

        builder.HasIndex(l => l.WarehouseId);

        builder.Property(l => l.Quantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(l => l.UnitCost)
            .HasPrecision(18, 4);

        builder.Property(l => l.LineType)
            .IsRequired();

        builder.Property(l => l.Notes)
            .HasMaxLength(500);

        builder.HasOne(l => l.Document)
            .WithMany(d => d.Lines)
            .HasForeignKey(l => l.InventoryDocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Product)
            .WithMany()
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Warehouse)
            .WithMany()
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
