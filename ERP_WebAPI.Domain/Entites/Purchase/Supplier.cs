using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class Supplier : EntiteAuditable, IEntrepriseEntite
{    
    public int EntrepriseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public int PaymentTermsDays { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = [];
    public ICollection<PurchaseReturn> PurchaseReturns { get; set; } = [];
    public ICollection<SupplierPayment> SupplierPayments { get; set; } = [];
}
