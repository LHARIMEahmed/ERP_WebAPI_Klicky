using System;
using ERP_WebAPI.Domain.Entites.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Inventory;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.HasKey(w => w.Id);

        builder.HasAlternateKey(w => new { w.EntrepriseId, w.Id });

        builder.HasIndex(w => new { w.EntrepriseId, w.Code })
            .IsUnique();

        builder.HasIndex(w => new { w.EntrepriseId, w.Name });

        builder.Property(w => w.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(w => w.Address)
            .HasMaxLength(300);

        builder.Property(w => w.IsActive)
            .IsRequired();

        builder.HasMany(w => w.StockItems)
            .WithOne(s => s.Warehouse)
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.InventoryDocuments)
            .WithOne(d => d.DefaultWarehouse)
            .HasForeignKey(d => d.DefaultWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.InventoryDocumentLines)
            .WithOne(l => l.Warehouse)
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
