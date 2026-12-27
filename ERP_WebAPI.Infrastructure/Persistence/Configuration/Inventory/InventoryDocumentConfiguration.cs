using System;
using ERP_WebAPI.Domain.Entites.Inventory;
using ERP_WebAPI.Domain.Enums.InventoryEnums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Inventory;

public class InventoryDocumentConfiguration : IEntityTypeConfiguration<InventoryDocument>
{
    public void Configure(EntityTypeBuilder<InventoryDocument> builder)
    {
        builder.HasKey(d => d.Id);

        builder.HasAlternateKey(d => new { d.EntrepriseId, d.Id });

        builder.HasIndex(d => new { d.EntrepriseId, d.DocNumber })
            .IsUnique();

        builder.HasIndex(d => new { d.EntrepriseId, d.DocDate });

        builder.HasIndex(d => new { d.EntrepriseId, d.DocType, d.Status });

        builder.HasIndex(d => new { d.EntrepriseId, d.BranchId });

        builder.HasIndex(d => new { d.EntrepriseId, d.SourceType, d.SourceId });

        builder.Property(d => d.DocNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.DocDate)
            .IsRequired();

        builder.Property(d => d.DocType)
            .IsRequired();

        builder.Property(d => d.Status)
            .IsRequired()
            .HasDefaultValue(InventoryDocumentStatus.Draft);

        builder.Property(d => d.Notes)
            .HasMaxLength(1000);

        builder.Property(d => d.SourceType)
            .HasMaxLength(100);

        builder.HasOne(d => d.DefaultWarehouse)
            .WithMany()
            .HasForeignKey(d => new { d.EntrepriseId, d.DefaultWarehouseId })
            .HasPrincipalKey(w => new { w.EntrepriseId, w.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Lines)
            .WithOne(l => l.Document)
            .HasForeignKey(l => l.InventoryDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}