using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.HR;

public class EmployeeLeave : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = default!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public LeaveType Type { get; set; } = LeaveType.AnnualLeave;
    public int TotalDays { get; set; }
    public string Reason { get; set; } = default!;
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public Guid? ApprovedBy { get; set; }
    public Employee? ApprovedByEmployee { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? RejectedBy { get; set; }
    public Employee? RejectedByEmployee { get; set; }
    public DateTime? RejectedAt { get; set; }
    public string? RejectionReason { get; set; }
    public Guid? CancelledBy { get; set; }
    public Employee? CancelledByEmployee { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public decimal? CurrentBalance { get; set; }
    public decimal? RemainingBalance { get; set; }
    public ICollection<LeaveAttachment> Attachments { get; set; } = new List<LeaveAttachment>();
    
}
