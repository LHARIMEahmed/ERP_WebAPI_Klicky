using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.SalesEnums;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesInvoice : EntiteAuditable, IEntrepriseEntite
{
    public int EntrepriseId { get; set;}
    public int? BranchId { get; set;}
    public string InvoiceNumber { get; set;} = default!;
    public DateTime InvoiceDate { get; set; }
    public DateTime? InvoiceDueDate { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public SalesInvoiceStatus Status { get; set; } = SalesInvoiceStatus.Draft;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal PaidAmount { get; set; }
    public string? Notes { get; set; }
    public Guid? PostedByUserId { get; set; }
    public DateTime? PostedAt { get; set; }
    public ICollection<SalesInvoiceLine> Lines { get; set; } = new List<SalesInvoiceLine>();
    public ICollection<SalesDelivery> Deliveries { get; set; } = new List<SalesDelivery>();
    public ICollection<SalesReceiptAllocation> ReceiptAllocations { get; set; } = new List<SalesReceiptAllocation>();
}
