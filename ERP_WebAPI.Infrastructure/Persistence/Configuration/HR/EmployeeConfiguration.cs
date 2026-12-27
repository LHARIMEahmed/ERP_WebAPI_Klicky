using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasAlternateKey(e => new { e.EntrepriseId, e.Id });

        builder.HasIndex(e => new { e.EntrepriseId, e.EmployeeCode })
            .IsUnique();
        
        builder.HasIndex(e => new { e.EntrepriseId, e.Email });

        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.DateOfBirth)
            .IsRequired();

        builder.Property(e => e.EmployeeCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(e => e.RIB)
            .HasMaxLength(34);
        
        builder.Property(e => e.BankName)
            .HasMaxLength(100);

        builder.Property(e => e.Gender)
            .IsRequired();
        
        builder.Property(e => e.Nationality)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(e => e.CIN)
            .IsRequired()
            .HasMaxLength(20);
        
        builder.Property(e => e.HireDate)   
            .IsRequired();
        
        builder.Property(e => e.Status)
            .IsRequired();

        builder.Property(e => e.AdressLine)
            .HasMaxLength(200);
        
        builder.Property(e => e.City)
            .HasMaxLength(100);
        
        builder.Property(e => e.Country)
            .HasMaxLength(100);

        builder.Property(e => e.Salary)
            .HasPrecision(18,2);
        
        builder.Property(e => e.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(e => e.ProfileImageUrl)
            .HasMaxLength(500);

        
        
        builder.HasOne(e => e.Manager)
            .WithMany(m => m.Subordinates)
            .HasForeignKey(e => new { e.EntrepriseId, e.ManagerId })
            .HasPrincipalKey(m => new { m.EntrepriseId, m.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Position)
            .WithMany(p => p.Employees)
            .HasForeignKey(e => new { e.EntrepriseId, e.PositionId })
            .HasPrincipalKey(p => new { p.EntrepriseId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => new { e.EntrepriseId, e.DepartmentId })
            .HasPrincipalKey(d => new { d.EntrepriseId, d.Id })
            .OnDelete(DeleteBehavior.Restrict);
        
        
    }
}
