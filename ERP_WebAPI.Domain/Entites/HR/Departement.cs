using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.HR;

public class Departement : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get ; set ; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public Guid? ManagerId { get; set; }
    public Employee? Manager { get; set; } 
    public bool IsActive { get; set; } = true;
    
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Position> Positions { get; set; } = new List<Position>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
