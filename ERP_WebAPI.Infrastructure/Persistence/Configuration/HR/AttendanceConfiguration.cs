using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasIndex(a => new { a.EntrepriseId, a.EmployeeId, a.Date })
            .IsUnique();

        builder.Property(a => a.Date)
            .IsRequired();

        builder.Property(a => a.Status)
            .IsRequired();
        
        builder.Property(a => a.WorkingHours)
            .HasPrecision(5, 2);

        builder.Property(a => a.OvertimeHours)
            .HasPrecision(5, 2);

        builder.Property(a => a.Notes)
            .HasMaxLength(500);
        
        builder.HasOne(a => a.Employee)
            .WithMany(e => e.EmployeeAttendances)
            .HasForeignKey(a => new { a.EntrepriseId, a.EmployeeId })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
