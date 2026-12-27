using System;
using ERP_WebAPI.Domain.Entites.Import;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Import;

public class ImportJobConfiguration : IEntityTypeConfiguration<ImportJob>
{
    public void Configure(EntityTypeBuilder<ImportJob> builder)
    {
        builder.HasKey(i => i.Id);

        builder.HasAlternateKey(i => new { i.EntrepriseId, i.Id });

        builder.HasIndex(i => new { i.EntrepriseId, i.Status });

        builder.HasIndex(i => new { i.EntrepriseId, i.DateCreation });

        builder.HasIndex(i => new { i.EntrepriseId, i.IdempotencyKey })
            .IsUnique();

        builder.Property(i => i.ImportEntityType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(i => i.FileStorageKey)
            .HasMaxLength(500);

        builder.Property(i => i.IdempotencyKey)
            .HasMaxLength(150);

        builder.Property(i => i.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.TotalRows)
            .IsRequired();

        builder.Property(i => i.SuccessCount)
            .IsRequired();

        builder.Property(i => i.FailureCount)
            .IsRequired();

        builder.Property(i => i.ErrorSummary)
            .HasMaxLength(2000);


    }
}
