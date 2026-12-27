using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class EmployeeLeaveConfiguration : IEntityTypeConfiguration<EmployeeLeave>
{
    public void Configure(EntityTypeBuilder<EmployeeLeave> builder)
    {
        builder.HasKey(el => el.Id);

        builder.HasAlternateKey(el => new { el.EntrepriseId, el.Id });

        builder.HasIndex(el => new { el.EntrepriseId, el.EmployeeId, el.StartDate, el.EndDate })
            .IsUnique();

        builder.Property(el => el.StartDate)
            .IsRequired();

        builder.Property(el => el.EndDate)
            .IsRequired();
        
        builder.Property(el => el.Type)
            .IsRequired();

        builder.Property(el => el.Reason)
            .HasMaxLength(500);

        builder.HasOne(el => el.Employee)
            .WithMany(e => e.EmployeeLeaves)
            .HasForeignKey(el => new { el.EntrepriseId, el.EmployeeId })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(el => el.Attachments)
            .WithOne(la => la.EmployeeLeave)
            .HasForeignKey(la => la.EmployeeLeaveId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(el => el.ApprovedByEmployee)
            .WithMany()
            .HasForeignKey(el => new { el.EntrepriseId, el.ApprovedBy })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(el => el.RejectedByEmployee)
            .WithMany()
            .HasForeignKey(el => new { el.EntrepriseId, el.RejectedBy })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(el => el.CancelledByEmployee)
            .WithMany()
            .HasForeignKey(el => new { el.EntrepriseId, el.CancelledBy })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

    }
}
