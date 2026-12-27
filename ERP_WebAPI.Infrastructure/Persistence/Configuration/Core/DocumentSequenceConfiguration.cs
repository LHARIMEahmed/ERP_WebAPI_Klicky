using System;
using ERP_WebAPI.Domain.Entites.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Core;

public class DocumentSequenceConfiguration : IEntityTypeConfiguration<DocumentSequence>
{
    public void Configure(EntityTypeBuilder<DocumentSequence> builder)
    {
        builder.HasKey(ds => ds.Id);

        // Ensure one sequence per company, document type and year-month
        builder.HasIndex(ds => new
        {
            ds.EntrepriseId,
            ds.DocumentType,
            ds.YearMonth
        })
        .IsUnique();

        builder.Property(ds => ds.DocumentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ds => ds.YearMonth)
            .IsRequired()
            .HasMaxLength(7);

        builder.Property(ds => ds.LastSequence)
            .IsRequired();

    }
}
