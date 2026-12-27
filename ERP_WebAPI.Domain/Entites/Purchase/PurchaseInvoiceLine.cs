using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Products;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class PurchaseInvoiceLine : EntiteAuditable
{
    public int PurchaseInvoiceId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int UnitId { get; set; }    
    public UnitOfMeasure Unit { get; set; } = null!;
    public decimal ConversionRate { get; set; } = 1.0000m;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public string? Notes { get; set; }
    public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
}
