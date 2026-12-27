using System;
using ERP_WebAPI.Domain.Entites.CRM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.CRM;

public class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasAlternateKey(l => new { l.EntrepriseId, l.Id });

        builder.HasIndex(l => new { l.EntrepriseId, l.Email });

        builder.HasIndex(l => new { l.EntrepriseId, l.Status });

        builder.HasIndex(l => new { l.EntrepriseId, l.Name });

        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(l => l.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(l => l.Phone)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(l => l.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(l => l.Position)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(l => l.Source)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(l => l.DealValue)
            .HasPrecision(18, 2);

        builder.Property(l => l.LastContactDate);

        builder.Property(l => l.ConvertedDate);

        builder.Property(l => l.CreatedAt)
            .IsRequired();

        builder.HasOne(l => l.AssignedEmployee)
            .WithMany()
            .HasForeignKey(l => new { l.EntrepriseId, l.AssignedTo })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.ConvertedToCustomer)
            .WithMany()
            .HasForeignKey(l => new { l.EntrepriseId, l.ConvertedToCustomerId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}