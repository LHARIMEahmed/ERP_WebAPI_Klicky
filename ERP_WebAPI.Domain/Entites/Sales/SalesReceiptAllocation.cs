using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.SalesEnums;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class SalesReceiptAllocation : EntiteBase
{
    public int SalesReceiptId { get; set; }
    public SalesReceipt SalesReceipt { get; set; } = default!;
    public int SalesInvoiceId { get; set; }
    public SalesInvoice SalesInvoice { get; set; } = default!;
    public decimal AllocatedAmount { get; set; }
}
