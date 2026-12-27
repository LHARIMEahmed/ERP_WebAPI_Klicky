using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.HR;

public class LeaveAttachment : IEntrepriseEntite    
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public Guid EmployeeLeaveId { get; set; }
    public EmployeeLeave EmployeeLeave { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Path { get; set; } = default!;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
