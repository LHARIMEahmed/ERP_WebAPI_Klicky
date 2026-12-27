using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasAlternateKey(s => new { s.EntrepriseId, s.Id });

        builder.HasIndex(s => new { s.EntrepriseId, s.Code })
            .IsUnique();

        builder.HasIndex(s => new { s.EntrepriseId, s.Name });

        builder.Property(s => s.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.CreditLimit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.PaymentTermsDays)
            .IsRequired();

        builder.Property(s => s.IsActive)
            .IsRequired();
    }
}