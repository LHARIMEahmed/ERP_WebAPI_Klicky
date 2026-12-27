using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Sales;

public class Customer : EntiteAuditable, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }

    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    
    public bool IsActive { get; set; } = true;

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<SalesReceipt> SalesReceipts { get; set; } = new List<SalesReceipt>();

}
