using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.HasKey(p => p.Id);
        builder.HasAlternateKey(p => new { p.EntrepriseId, p.Id });

        builder.HasIndex(p => new { p.EntrepriseId, p.Name })
            .IsUnique();

        builder.Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Description)
            .HasMaxLength(500);
        
        builder.Property(p => p.Level)
            .IsRequired();
        
        builder.HasOne(p => p.Departement)
            .WithMany(d => d.Positions)
            .HasForeignKey(p => new { p.EntrepriseId, p.DepartementId })
            .HasPrincipalKey(d => new { d.EntrepriseId, d.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
