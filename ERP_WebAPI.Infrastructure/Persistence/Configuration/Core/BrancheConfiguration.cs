using System;
using ERP_WebAPI.Domain.Entites.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Core;

public class BrancheConfiguration : IEntityTypeConfiguration<Branche>
{
    public void Configure(EntityTypeBuilder<Branche> builder)
    {
        builder.HasKey(b => b.Id);

        builder.HasIndex(b => new { b.EntrepriseId, b.Code })
            .IsUnique();

        builder.HasIndex(b => new { b.EntrepriseId, b.Name });

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.Address)
            .HasMaxLength(250);

        builder.Property(b => b.IsActive)
            .IsRequired();

    }

    
}
