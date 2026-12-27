using System;
using ERP_WebAPI.Domain.Entites.Sales;
using ERP_WebAPI.Domain.Enums.SalesEnums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesReturnConfiguration : IEntityTypeConfiguration<SalesReturn>
{
    public void Configure(EntityTypeBuilder<SalesReturn> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasAlternateKey(r => new { r.EntrepriseId, r.Id });

        builder.HasIndex(r => new { r.EntrepriseId, r.ReturnNumber })
            .IsUnique();

        builder.HasIndex(r => new { r.EntrepriseId, r.ReturnDate });

        builder.HasIndex(r => new { r.EntrepriseId, r.CustomerId });

        builder.HasIndex(r => new { r.EntrepriseId, r.WarehouseId });

        builder.HasIndex(r => new { r.EntrepriseId, r.SalesInvoiceId });

        builder.HasIndex(r => new { r.EntrepriseId, r.Status });

        builder.HasIndex(r => new { r.EntrepriseId, r.BranchId });

        builder.Property(r => r.ReturnNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.ReturnDate)
            .IsRequired();

        builder.Property(r => r.Status)
            .IsRequired()
            .HasDefaultValue(SalesReturnStatus.Draft);

        builder.Property(r => r.SubTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.GrandTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.Reason)
            .HasMaxLength(1000);

        builder.Property(r => r.Notes)
            .HasMaxLength(1000);

        builder.HasOne(r => r.SalesInvoice)
            .WithMany()
            .HasForeignKey(r => new { r.EntrepriseId, r.SalesInvoiceId })
            .HasPrincipalKey(i => new { i.EntrepriseId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => new { r.EntrepriseId, r.CustomerId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Warehouse)
            .WithMany()
            .HasForeignKey(r => new { r.EntrepriseId, r.WarehouseId })
            .HasPrincipalKey(w => new { w.EntrepriseId, w.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Lines)
            .WithOne(l => l.SalesReturn)
            .HasForeignKey(l => l.SalesReturnId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
