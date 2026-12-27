using System;
using ERP_WebAPI.Domain.Entites.Import;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Import;

public class ImportJobResultConfiguration : IEntityTypeConfiguration<ImportJobResult>
{
    public void Configure(EntityTypeBuilder<ImportJobResult> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasIndex(r => new { r.ImportJobId, r.RowNumber })
            .IsUnique();

        builder.Property(r => r.RowNumber)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.ErrorMessage)
            .HasMaxLength(2000);

        builder.Property(r => r.RawData)
            .HasColumnType("nvarchar(max)");

        builder.HasOne(r => r.ImportJob)
            .WithMany(i => i.Results)
            .HasForeignKey(r => r.ImportJobId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
