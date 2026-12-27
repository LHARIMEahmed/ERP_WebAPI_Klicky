using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Inventory;
using ERP_WebAPI.Domain.Enums.PurchaseEnums;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class PurchaseReturn : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string ReturnNumber { get; set; } = string.Empty;
    public DateOnly ReturnDate { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public int? PurchaseInvoiceId { get; set; }
    public PurchaseReturnStatus Status { get; set; } = PurchaseReturnStatus.Draft;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string? Reason { get; set; }
    public int? InventoryDocumentId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public PurchaseInvoice? PurchaseInvoice { get; set; }
    public ICollection<PurchaseReturnLine> Lines { get; set; } = [];
}
