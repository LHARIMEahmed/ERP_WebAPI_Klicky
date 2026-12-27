using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Products;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesReturnLine : EntiteBase
{
    public int SalesReturnId { get; set; }
    public SalesReturn SalesReturn { get; set; } = default!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int UnitId { get; set; }
    public UnitOfMeasure Unit { get; set; } = default!;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public string? Notes { get; set; }
}
