using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class SupplierPaymentAllocation : EntiteBase
{
    public int SupplierPaymentId { get; set; }
    public SupplierPayment SupplierPayment { get; set; } = null!;
    public int PurchaseInvoiceId { get; set; }
    public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
    public decimal AllocatedAmount { get; set; }
}
