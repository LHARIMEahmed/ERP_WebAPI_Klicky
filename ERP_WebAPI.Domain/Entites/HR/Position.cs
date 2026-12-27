using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.HR;

public class Position : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public PositionLevel Level { get; set; } = PositionLevel.Junior;
    public Guid DepartementId { get; set; }
    public Departement Departement { get; set; } = default!;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
