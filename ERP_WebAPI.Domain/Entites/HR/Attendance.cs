using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.HR;

public class Attendance : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly? CheckInTime { get; set; }
    public TimeOnly? CheckOutTime { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;
    public decimal WorkingHours { get; set; }
    public decimal? OvertimeHours { get; set; }
    public string? Notes { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = default!;


    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Guid CreatedBy { get; set; }
    public Guid UpdatedBy { get; set; }

}
