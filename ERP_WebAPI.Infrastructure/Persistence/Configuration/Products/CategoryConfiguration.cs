using System;
using ERP_WebAPI.Domain.Entites.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Products;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasAlternateKey(c => new { c.EntrepriseId, c.Id });

        builder.HasIndex(c => new { c.EntrepriseId, c.Name });

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        builder.HasOne(c => c.ParentCategory)
            .WithMany(c => c.Children)
            .HasForeignKey(c => new { c.EntrepriseId, c.ParentCategoryId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
