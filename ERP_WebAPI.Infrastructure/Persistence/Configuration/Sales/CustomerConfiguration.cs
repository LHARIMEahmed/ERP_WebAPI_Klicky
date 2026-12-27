using System;
using ERP_WebAPI.Domain.Entites.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasAlternateKey(c => new { c.EntrepriseId, c.Id });

        builder.HasIndex(c => new { c.EntrepriseId, c.Code })
            .IsUnique();

        builder.HasIndex(c => new { c.EntrepriseId, c.Name });

        builder.HasIndex(c => new { c.EntrepriseId, c.Email });

        builder.HasIndex(c => new { c.EntrepriseId, c.Phone });

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Email)
            .HasMaxLength(256);

        builder.Property(c => c.Phone)
            .HasMaxLength(30);

        builder.Property(c => c.Address)
            .HasMaxLength(500);

        builder.Property(c => c.IsActive)
            .IsRequired();
    }
}