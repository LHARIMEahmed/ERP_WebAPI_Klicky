using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Inventory;
using ERP_WebAPI.Domain.Enums.SalesEnums;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesReturn : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public int? BranchId { get; set; }
    public string ReturnNumber { get; set; } = default!;
    public DateTime ReturnDate { get; set; }
    public int? SalesInvoiceId { get; set; }
    public SalesInvoice? SalesInvoice { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = default!;
    public SalesReturnStatus Status { get; set; } = SalesReturnStatus.Draft;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public Guid? PostedByUserId { get; set; }
    public DateTime? PostedAt { get; set; }
    public int? InventoryDocumentId { get; set; }
    public ICollection<SalesReturnLine> Lines { get; set; } = new List<SalesReturnLine>();
}
