using System;
using ERP_WebAPI.Domain.Entites.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Products;

public class UnitOfMeasureConfiguration : IEntityTypeConfiguration<UnitOfMeasure>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
    {
        builder.HasKey(u => u.Id);

        builder.HasAlternateKey(u => new { u.EntrepriseId, u.Id });

        builder.HasIndex(u => new { u.EntrepriseId, u.Name })
            .IsUnique();

        builder.HasIndex(u => new { u.EntrepriseId, u.Symbol })
            .IsUnique();

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Symbol)
            .IsRequired()
            .HasMaxLength(20);
    }
}
