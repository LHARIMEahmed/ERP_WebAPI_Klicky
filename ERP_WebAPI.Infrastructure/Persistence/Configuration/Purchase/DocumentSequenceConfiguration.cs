using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class DocumentSequenceConfiguration : IEntityTypeConfiguration<DocumentSequence>
{
    public void Configure(EntityTypeBuilder<DocumentSequence> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasAlternateKey(s => new { s.EntrepriseId, s.Id });

        builder.HasIndex(s => new
        {
            s.EntrepriseId,
            s.DocumentType,
            s.YearMonth
        })
        .IsUnique();

        builder.Property(s => s.DocumentType)
            .IsRequired();

        builder.Property(s => s.YearMonth)
            .IsRequired();

        builder.Property(s => s.LastSequence)
            .IsRequired()
            .HasDefaultValue(0);
    }
}