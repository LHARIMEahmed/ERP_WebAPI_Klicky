using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Products;

namespace ERP_WebAPI.Domain.Entites.Inventory;

public class StockItem : EntiteBase,IEntrepriseEntite
{
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int EntrepriseId { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal? MinQuantity { get; set; }   
    public decimal? MaxQuantity { get; set; }  
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    public decimal AverageUnitCost { get; set; }
    public Warehouse Warehouse { get; set; } = default!;
    public Product Product { get; set; } = default!;
}
