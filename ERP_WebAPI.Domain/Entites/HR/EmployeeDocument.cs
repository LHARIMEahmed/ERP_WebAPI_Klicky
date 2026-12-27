using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.HR;

public class EmployeeDocument : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Type { get; set; } = default!;
    public string Path { get; set; } = default!;
    public string Extension { get; set; } = default!;
    public long Size { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public Guid UploadedBy { get; set; }

}
