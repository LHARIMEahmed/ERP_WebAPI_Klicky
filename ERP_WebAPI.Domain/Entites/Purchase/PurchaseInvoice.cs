using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Inventory;
using ERP_WebAPI.Domain.Enums.PurchaseEnums;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class PurchaseInvoice : EntiteAuditable, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public DateOnly DueDate { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public PurchaseInvoiceStatus Status { get; set; } = PurchaseInvoiceStatus.Draft;
    public PurchasePaymentStatus PaymentStatus { get; set; } = PurchasePaymentStatus.Unpaid;
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal PaidAmount { get; set; }
    public int? InventoryDocumentId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public ICollection<PurchaseInvoiceLine> Lines { get; set; } = [];
    public ICollection<SupplierPaymentAllocation> PaymentAllocations { get; set; } = [];
    
}
