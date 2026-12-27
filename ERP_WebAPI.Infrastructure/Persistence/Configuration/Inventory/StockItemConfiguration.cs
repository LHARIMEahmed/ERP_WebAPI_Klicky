using System;
using ERP_WebAPI.Domain.Entites.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Inventory;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasIndex(s => new { s.EntrepriseId, s.WarehouseId, s.ProductId })
            .IsUnique();

        builder.HasIndex(s => new { s.EntrepriseId, s.ProductId });

        builder.Property(s => s.QuantityOnHand)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(s => s.MinQuantity)
            .HasPrecision(18, 4);

        builder.Property(s => s.MaxQuantity)
            .HasPrecision(18, 4);

        builder.Property(s => s.AverageUnitCost)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(s => s.LastUpdatedAt)
            .IsRequired();


        builder.HasOne(s => s.Warehouse)
            .WithMany(w => w.StockItems)
            .HasForeignKey(s => new { s.EntrepriseId, s.WarehouseId })
            .HasPrincipalKey(w => new { w.EntrepriseId, w.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Product)
            .WithMany()
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
