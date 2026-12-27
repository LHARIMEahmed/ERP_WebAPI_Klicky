using System;
using ERP_WebAPI.Domain.Entites.Sales;
using ERP_WebAPI.Domain.Enums.SalesEnums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesDeliveryConfiguration : IEntityTypeConfiguration<SalesDelivery>
{
    public void Configure(EntityTypeBuilder<SalesDelivery> builder)
    {
        builder.HasKey(d => d.Id);

        builder.HasAlternateKey(d => new { d.EntrepriseId, d.Id });

        builder.HasIndex(d => new { d.EntrepriseId, d.DeliveryNumber })
            .IsUnique();

        builder.HasIndex(d => new { d.EntrepriseId, d.DeliveryDate });

        builder.HasIndex(d => new { d.EntrepriseId, d.SalesInvoiceId });

        builder.HasIndex(d => new { d.EntrepriseId, d.CustomerId });

        builder.HasIndex(d => new { d.EntrepriseId, d.WarehouseId });

        builder.HasIndex(d => new { d.EntrepriseId, d.Status });

        builder.HasIndex(d => new { d.EntrepriseId, d.BranchId });

        builder.Property(d => d.DeliveryNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.DeliveryDate)
            .IsRequired();

        builder.Property(d => d.Status)
            .IsRequired()
            .HasDefaultValue(SalesDeliveryStatus.Draft);

        builder.Property(d => d.Notes)
            .HasMaxLength(1000);

        builder.HasOne(d => d.SalesInvoice)
            .WithMany()
            .HasForeignKey(d => new { d.EntrepriseId, d.SalesInvoiceId })
            .HasPrincipalKey(i => new { i.EntrepriseId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Customer)
            .WithMany()
            .HasForeignKey(d => new { d.EntrepriseId, d.CustomerId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Warehouse)
            .WithMany()
            .HasForeignKey(d => new { d.EntrepriseId, d.WarehouseId })
            .HasPrincipalKey(w => new { w.EntrepriseId, w.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Lines)
            .WithOne(l => l.SalesDelivery)
            .HasForeignKey(l => l.SalesDeliveryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}