using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class LeaveAttachmentConfiguration : IEntityTypeConfiguration<LeaveAttachment>
{
    public void Configure(EntityTypeBuilder<LeaveAttachment> builder)
    {
        builder.HasKey(la => la.Id);

        builder.HasIndex(la => new { la.EntrepriseId, la.Id, la.Name })
            .IsUnique();

        builder.Property(la => la.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(la => la.Path)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(la => la.EmployeeLeave)
            .WithMany(l => l.Attachments)
            .HasForeignKey(la => new { la.EntrepriseId, la.EmployeeLeaveId })
            .HasPrincipalKey(l => new { l.EntrepriseId, l.Id })
            .OnDelete(DeleteBehavior.Cascade);
    }
}
