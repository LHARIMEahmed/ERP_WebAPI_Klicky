using System;
using ERP_WebAPI.Domain.Entites.Contacts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Contacts;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasAlternateKey(x => new { x.EntrepriseId, x.Id });

        builder.HasIndex(c => new { c.EntrepriseId, c.FullName });

        builder.HasIndex(c => new { c.EntrepriseId, c.Email });

        builder.Property(c => c.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Email)
            .HasMaxLength(150);

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(c => c.Position)
            .HasMaxLength(150);

        builder.Property(c => c.Location)
            .HasMaxLength(250);

        builder.Property(c => c.ProfileLink)
            .HasMaxLength(500);

        builder.Property(c => c.Notes)
            .HasMaxLength(1000);

        builder.Property(c => c.IsFavorite)
            .IsRequired();

        builder.HasOne(c => c.Customer)
            .WithMany()
            .HasForeignKey(c => new { c.EntrepriseId, c.CustomerId })
            .HasPrincipalKey(x => new { x.EntrepriseId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Lead)
            .WithMany()
            .HasForeignKey(c => new { c.EntrepriseId, c.LeadId })
            .HasPrincipalKey(x => new { x.EntrepriseId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Supplier)
            .WithMany()
            .HasForeignKey(c => new { c.EntrepriseId, c.SupplierId })
            .HasPrincipalKey(x => new { x.EntrepriseId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
