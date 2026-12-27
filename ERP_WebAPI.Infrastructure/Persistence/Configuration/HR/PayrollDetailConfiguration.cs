using System;
using ERP_WebAPI.Domain.Entites.HR;
using Microsoft.EntityFrameworkCore;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.HR;

public class PayrollDetailConfiguration : IEntityTypeConfiguration<PayrollDetail>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PayrollDetail> builder)
    {
        builder.HasKey(pd => pd.Id);

        builder.HasIndex(pd => new { pd.EntrepriseId, pd.PayrollId });

        builder.Property(pd => pd.EntrepriseId)
            .IsRequired();

        builder.Property(pd => pd.PayrollId)
            .IsRequired();

        builder.Property(pd => pd.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(pd => pd.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(pd => pd.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasOne(pd => pd.Payroll)
            .WithMany(p => p.PayrollDetails)
            .HasForeignKey(pd => new { pd.EntrepriseId, pd.PayrollId })
            .HasPrincipalKey(p => new { p.EntrepriseId, p.Id })
            .OnDelete(DeleteBehavior.Cascade);

    }
}
