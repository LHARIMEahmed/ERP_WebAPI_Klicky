using System;
using ERP_WebAPI.Domain.Entites.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Products;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasAlternateKey(p => new { p.EntrepriseId, p.Id });

        builder.HasIndex(p => new { p.EntrepriseId, p.Code })
            .IsUnique();

        builder.HasIndex(p => new { p.EntrepriseId, p.Name });

        builder.HasIndex(p => new { p.EntrepriseId, p.CategoryId });

        builder.Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.DefaultPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.MinQuantity)
            .HasPrecision(18, 4);

        builder.Property(p => p.Barcode)
            .HasMaxLength(100);

        builder.Property(p => p.IsActive)
            .IsRequired();

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => new { p.EntrepriseId, p.CategoryId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.UnitOfMeasure)
            .WithMany(u => u.Products)
            .HasForeignKey(p => new { p.EntrepriseId, p.UnitOfMeasureId })
            .HasPrincipalKey(u => new { u.EntrepriseId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
