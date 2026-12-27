using System;
using ERP_WebAPI.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Identity;

public class ApplicationUserConfiguration
    : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.IsDeleted)
            .HasDefaultValue(false);

        builder.HasOne(u => u.Entreprise)
            .WithMany()
            .HasForeignKey(u => u.EntrepriseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(u => u.DeletedBy)
            .WithMany()
            .HasForeignKey(u => u.DeletedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(u => new { u.EntrepriseId, u.Email });

        builder.HasIndex(u => new { u.EntrepriseId, u.UserName });
    }
}
