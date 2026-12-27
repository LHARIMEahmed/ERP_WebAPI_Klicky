using System;
using ERP_WebAPI.Domain.Entites.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Purchase;

public class SupplierPaymentAllocationConfiguration
    : IEntityTypeConfiguration<SupplierPaymentAllocation>
{
    public void Configure(EntityTypeBuilder<SupplierPaymentAllocation> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasIndex(a => a.SupplierPaymentId);

        builder.HasIndex(a => a.PurchaseInvoiceId);

        builder.HasIndex(a => new
        {
            a.SupplierPaymentId,
            a.PurchaseInvoiceId
        })
        .IsUnique();

        builder.Property(a => a.AllocatedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(a => a.SupplierPayment)
            .WithMany(p => p.Allocations)
            .HasForeignKey(a => a.SupplierPaymentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.PurchaseInvoice)
            .WithMany(i => i.PaymentAllocations)
            .HasForeignKey(a => a.PurchaseInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}