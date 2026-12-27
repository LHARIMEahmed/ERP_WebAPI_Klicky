using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Products;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesDeliveryLine : EntiteBase
{
    public int SalesDeliveryId { get; set; }
    public SalesDelivery SalesDelivery { get; set; } = default!;
    public int SalesInvoiceLineId { get; set; }
    public SalesInvoiceLine SalesInvoiceLine { get; set; } = default!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int UnitId { get; set; }
    public UnitOfMeasure Unit { get; set; } = default!;
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
