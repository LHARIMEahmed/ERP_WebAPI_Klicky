using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.InventoryEnums;

namespace ERP_WebAPI.Domain.Entites.Inventory;

public class InventoryDocument : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public int? BranchId { get; set; }
    public string DocNumber { get; set; } = default!;
    public DateTime DocDate { get; set; }
    public InventoryDocumentType DocType { get; set; }
    public InventoryDocumentStatus Status { get; set; } = InventoryDocumentStatus.Draft;
    public int? DefaultWarehouseId { get; set; }
    public string? Notes { get; set; }
    public Guid? PostedByUserId { get; set; }
    public DateTime? PostedAt { get; set; }
    public string? SourceType { get; set; }
    public int? SourceId { get; set; }
    public Warehouse? DefaultWarehouse { get; set; }
    public ICollection<InventoryDocumentLine> Lines { get; set; } = new List<InventoryDocumentLine>();
}
