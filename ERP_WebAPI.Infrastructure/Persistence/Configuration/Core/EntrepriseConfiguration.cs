using System;
using ERP_WebAPI.Domain.Entites.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Core;

public class EntrepriseConfiguration : IEntityTypeConfiguration<Entreprise>
{
    public void Configure(EntityTypeBuilder<Entreprise> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.LegalName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.CommercialName)
            .HasMaxLength(200);

        builder.Property(e => e.TaxIdentifier)
            .HasMaxLength(50);

        builder.HasIndex(e => e.TaxIdentifier)
            .IsUnique()
            .HasFilter("[TaxIdentifier] IS NOT NULL");

        builder.Property(e => e.Address)
            .HasMaxLength(300);

        builder.Property(e => e.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(e => e.Email)
            .HasMaxLength(150);

        builder.Property(e => e.IsActive)
            .IsRequired();
    }

    
}
