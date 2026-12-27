using System;
using ERP_WebAPI.Domain.Entites.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Core;

public class ModuleEntrepriseConfiguration : IEntityTypeConfiguration<ModuleEntreprise>
{
    public void Configure(EntityTypeBuilder<ModuleEntreprise> builder)
    {
        builder.HasKey(me => me.Id);

        builder.HasIndex(me => new {me.EntrepriseId,me.ModuleId})
        .IsUnique();

        builder.Property(me => me.IsActivated)
            .IsRequired();

        builder.Property(me => me.ActivationDate)
            .IsRequired();

        builder.Property(me => me.DeactivationDate);

        builder.HasOne(me => me.Entreprise)
            .WithMany(e => e.ModuleEntreprises)
            .HasForeignKey(me => me.EntrepriseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(me => me.Module)
            .WithMany(m => m.ModuleEntreprises)
            .HasForeignKey(me => me.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    
}
