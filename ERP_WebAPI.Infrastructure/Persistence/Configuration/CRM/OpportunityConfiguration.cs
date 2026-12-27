using System;
using ERP_WebAPI.Domain.Entites.CRM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.CRM;

public class OpportunityConfiguration : IEntityTypeConfiguration<Opportunity>
{
    public void Configure(EntityTypeBuilder<Opportunity> builder)
    {
        builder.HasKey(o => o.Id);

        builder.HasIndex(o => new { o.EntrepriseId, o.DealName });

        builder.HasIndex(o => new { o.EntrepriseId, o.DealStage });

        builder.HasIndex(o => new { o.EntrepriseId, o.CustomerId });

        builder.HasIndex(o => new { o.EntrepriseId, o.LeadId });

        builder.Property(o => o.DealName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(o => o.DealValue)
            .HasPrecision(18, 2);

        builder.Property(o => o.DealStage)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey(o => new { o.EntrepriseId, o.CustomerId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Lead)
            .WithMany()
            .HasForeignKey(o => new { o.EntrepriseId, o.LeadId })
            .HasPrincipalKey(l => new { l.EntrepriseId, l.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.AssignedEmployee)
            .WithMany()
            .HasForeignKey(o => new { o.EntrepriseId, o.AssignedTo })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
