using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Inventory;
using ERP_WebAPI.Domain.Enums.SalesEnums;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesDelivery : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public int? BranchId { get; set; }
    public string DeliveryNumber { get; set; } = default!;
    public DateTime DeliveryDate { get; set; }
    public int SalesInvoiceId { get; set; }
    public SalesInvoice SalesInvoice { get; set; } = default!;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = default!;
    public SalesDeliveryStatus Status { get; set; } = SalesDeliveryStatus.Draft;
    public string? Notes { get; set; }
    public Guid? PostedByUserId { get; set; }
    public DateTime? PostedAt { get; set; }
    public int? InventoryDocumentId { get; set; }

    public ICollection<SalesDeliveryLine> Lines { get; set; } = new List<SalesDeliveryLine>();
}
