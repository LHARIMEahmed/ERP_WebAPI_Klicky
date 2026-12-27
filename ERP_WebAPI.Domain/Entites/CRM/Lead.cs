using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.HR;
using ERP_WebAPI.Domain.Entites.Sales;

namespace ERP_WebAPI.Domain.Entites.CRM;

public class Lead : EntiteBase, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string CompanyName { get; set; } = default!;
    public string Position { get; set; } = default!;
    public string Source { get; set; } = default!;
    public string Status { get; set; } = default!;
    public decimal? DealValue { get; set; }
    public DateTime? LastContactDate { get; set; }
    public Guid? AssignedTo { get; set; }
    public Employee? AssignedEmployee { get; set; }
    public int? ConvertedToCustomerId { get; set; }
    public Customer? ConvertedToCustomer { get; set; }
    public DateTime? ConvertedDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}
