using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.HR;
using ERP_WebAPI.Domain.Entites.Sales;
using ERP_WebAPI.Domain.Enums.CRMEnums;

namespace ERP_WebAPI.Domain.Entites.CRM;

public class Opportunity : EntiteBase, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string DealName { get; set; } = default!;
    
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; } = default!;

    public int? LeadId { get; set; }
    public Lead? Lead { get; set; } = default!;

    public decimal? DealValue { get; set; }
    public DealStage DealStage { get; set; } = default!;

    public DateOnly? ExpectedCloseDate { get; set; }
    
    public Guid? AssignedTo { get; set; }
    public Employee? AssignedEmployee { get; set; } = default!;

}
