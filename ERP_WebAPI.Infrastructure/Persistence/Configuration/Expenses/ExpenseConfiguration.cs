using System;
using ERP_WebAPI.Domain.Entites.Expenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_WebAPI.Infrastructure.Persistence.Configuration.Expenses;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasIndex(e => new { e.EntrepriseId, e.ExpenseDate });

        builder.HasIndex(e => new { e.EntrepriseId, e.Status });

        builder.HasIndex(e => new { e.EntrepriseId, e.ExpenseCategoryId });

        builder.HasIndex(e => new { e.EntrepriseId, e.ReferenceNumber });

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(e => e.VendorName)
            .HasMaxLength(200);

        builder.Property(e => e.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.ExpenseDate)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.PaymentMethod)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.Notes)
            .HasMaxLength(1000);

        builder.Property(e => e.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(e => e.IsArchived)
            .IsRequired();

        builder.HasOne(e => e.Supplier)
            .WithMany()
            .HasForeignKey(e => new { e.EntrepriseId, e.SupplierId })
            .HasPrincipalKey(s => new { s.EntrepriseId, s.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Category)
            .WithMany(c => c.Expenses)
            .HasForeignKey(e => new { e.EntrepriseId, e.ExpenseCategoryId })
            .HasPrincipalKey(c => new { c.EntrepriseId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
