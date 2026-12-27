using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.SalesEnums;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesReceipt : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public int? BranchId { get; set; }
    public string ReceiptNumber { get; set; } = default!;
    public DateTime ReceiptDate { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public SalesReceiptsStatus Status { get; set; } = SalesReceiptsStatus.Draft;
    public string? Notes { get; set; }
    public Guid? PostedByUserId { get; set; }
    public DateTime? PostedAt { get; set; }
    public ICollection<SalesReceiptAllocation> Allocations { get; set; } = new List<SalesReceiptAllocation>();
}
