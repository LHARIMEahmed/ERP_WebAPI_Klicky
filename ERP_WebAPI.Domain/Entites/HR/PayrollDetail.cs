using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.HR;

public class PayrollDetail : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public Guid PayrollId { get; set; }
    public Payroll Payroll { get; set; } = default!;
    public PayrollDetailType Type { get; set; } 
    public decimal Amount { get; set; }
    public string Description { get; set; } = default!;
}
