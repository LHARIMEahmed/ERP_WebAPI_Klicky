using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Inventory;

public class Warehouse : EntiteBase,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }        
    public int? BranchId { get; set; } 
    public string Code { get; set; } = default!; 
    public string Name { get; set; } = default!;
    public string? Address { get; set; }         
    public bool IsActive { get; set; } = true;   
    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
    public ICollection<InventoryDocument> InventoryDocuments { get; set; } = new List<InventoryDocument>();
    public ICollection<InventoryDocumentLine> InventoryDocumentLines { get; set; } = new List<InventoryDocumentLine>();
    
}
