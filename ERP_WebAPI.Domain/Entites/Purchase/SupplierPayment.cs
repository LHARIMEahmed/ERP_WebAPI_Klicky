using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.PurchaseEnums;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class SupplierPayment : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string PaymentNumber { get; set; } = string.Empty;
    public DateOnly PaymentDate { get; set; }
    public int SupplierId { get; set; }
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public SupplierPaymentStatus Status { get; set; } 
    public Supplier Supplier { get; set; } = null!;
    public ICollection<SupplierPaymentAllocation> Allocations { get; set; } = [];
}
