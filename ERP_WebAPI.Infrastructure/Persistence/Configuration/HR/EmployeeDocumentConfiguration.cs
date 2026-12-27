using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class EmployeeDocumentConfiguration : IEntityTypeConfiguration<EmployeeDocument>
{
    public void Configure(EntityTypeBuilder<EmployeeDocument> builder)
    {
        builder.HasKey(ed => ed.Id);

        builder.HasIndex(ed => new { ed.EntrepriseId, ed.EmployeeId, ed.Name })
            .IsUnique();

        builder.Property(ed => ed.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(ed => ed.Type)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ed => ed.Path)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ed => ed.Extension)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(ed => ed.Size)
            .IsRequired();

        builder.Property(ed => ed.UploadedAt)
            .IsRequired();

        builder.HasOne(ed => ed.Employee)
            .WithMany(e => e.EmployeeDocuments)
            .HasForeignKey(ed => new { ed.EntrepriseId, ed.EmployeeId })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
