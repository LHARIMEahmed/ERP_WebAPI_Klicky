using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
{
    public void Configure(EntityTypeBuilder<Payroll> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasAlternateKey(p => new { p.EntrepriseId, p.Id });

        builder.HasIndex(p => new { p.EntrepriseId, p.EmployeeId, p.Month, p.Year })
            .IsUnique();

        builder.Property(p => p.Month)
            .IsRequired();

        builder.Property(p => p.Year)
            .IsRequired();

        builder.Property(p => p.BasicSalary)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.Allowances)
            .HasPrecision(18, 2);

        builder.Property(p => p.Deductions)
            .HasPrecision(18, 2);

        builder.Property(p => p.NetSalary)
            .IsRequired()
            .HasPrecision(18, 2);
        
        builder.Property(p => p.TotalWorkingDays)
            .IsRequired();

        builder.Property(p => p.TotalPresentDays)
            .IsRequired();

        builder.Property(p => p.TotalAbsentDays)
            .IsRequired();

        builder.Property(p => p.UnpaidLeaveDays)
            .IsRequired();

        builder.Property(p => p.OvertimeHours)
            .HasPrecision(10, 2)
            .IsRequired();
        
        builder.Property(p => p.BankAccountNumber)
            .HasMaxLength(50);

        builder.Property(p => p.TransactionReference)
            .HasMaxLength(150);

        builder.Property(p => p.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.HasOne(p => p.Employee)
            .WithMany(e => e.Payrolls)
            .HasForeignKey(p => new { p.EntrepriseId, p.EmployeeId })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(p => p.ProcessedByEmployee)
            .WithMany()
            .HasForeignKey(p => new { p.EntrepriseId, p.ProcessedBy })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.HasOne(p => p.PaidByEmployee)
            .WithMany()
            .HasForeignKey(p => new { p.EntrepriseId, p.PaidBy })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.HasOne(p => p.ApprovedByEmployee)
            .WithMany()
            .HasForeignKey(p => new { p.EntrepriseId, p.ApprovedBy })
            .HasPrincipalKey(e => new { e.EntrepriseId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);


    }
}
