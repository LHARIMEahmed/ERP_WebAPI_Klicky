using System;
using ERP_WebAPI.Domain.Entites.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Sales;

public class SalesReceiptAllocationConfiguration
    : IEntityTypeConfiguration<SalesReceiptAllocation>
{
    public void Configure(EntityTypeBuilder<SalesReceiptAllocation> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasIndex(a => a.SalesReceiptId);

        builder.HasIndex(a => a.SalesInvoiceId);

        builder.HasIndex(a => new
        {
            a.SalesReceiptId,
            a.SalesInvoiceId
        })
        .IsUnique();

        builder.Property(a => a.AllocatedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(a => a.SalesReceipt)
            .WithMany(r => r.Allocations)
            .HasForeignKey(a => a.SalesReceiptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.SalesInvoice)
            .WithMany(i => i.ReceiptAllocations)
            .HasForeignKey(a => a.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
