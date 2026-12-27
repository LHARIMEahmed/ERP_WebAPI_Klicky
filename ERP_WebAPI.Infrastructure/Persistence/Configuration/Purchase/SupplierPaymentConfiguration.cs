using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasAlternateKey(p => new { p.EntrepriseId, p.Id });

        builder.HasIndex(p => new { p.EntrepriseId, p.PaymentNumber })
            .IsUnique();

        builder.HasIndex(p => new { p.EntrepriseId, p.PaymentDate });

        builder.HasIndex(p => new { p.EntrepriseId, p.SupplierId });

        builder.HasIndex(p => new { p.EntrepriseId, p.Status });

        builder.Property(p => p.PaymentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.PaymentDate)
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Reference)
            .HasMaxLength(100);

        builder.Property(p => p.Notes)
            .HasMaxLength(1000);

        builder.Property(p => p.Status)
            .IsRequired();

        builder.HasOne(p => p.Supplier)
            .WithMany(s => s.SupplierPayments)
            .HasForeignKey(p => new { p.EntrepriseId, p.SupplierId })
            .HasPrincipalKey(s => new { s.EntrepriseId, s.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Allocations)
            .WithOne(a => a.SupplierPayment)
            .HasForeignKey(a => a.SupplierPaymentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}