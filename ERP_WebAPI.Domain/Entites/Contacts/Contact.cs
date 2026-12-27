using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.CRM;
using ERP_WebAPI.Domain.Entites.Purchase;
using ERP_WebAPI.Domain.Entites.Sales;

namespace ERP_WebAPI.Domain.Entites.Contacts;

public class Contact : EntiteAuditable , IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public required string FullName { get; set; }

    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public string? Position { get; set; }

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int? LeadId { get; set; }
    public Lead? Lead { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public string? Location { get; set; }
    public string? ProfileLink { get; set; }

    public string? Notes { get; set; }
    public bool IsFavorite { get; set; }
}
