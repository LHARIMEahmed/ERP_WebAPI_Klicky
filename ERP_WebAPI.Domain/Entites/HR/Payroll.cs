using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.HR;

public class Payroll : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = default!;
    public int Month { get; set; }
    public int Year { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetSalary { get; set; }

    public int TotalWorkingDays { get; set; }
    public int TotalPresentDays { get; set; }
    public int TotalAbsentDays { get; set; }
    public int UnpaidLeaveDays { get; set; }

    public decimal OvertimeHours { get; set; }
    public PayrollStatus Status { get; set; } = PayrollStatus.Draft;
    public DateTime? ProcessedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.BankTransfer;
    public string? BankAccountNumber { get; set; }
    public string? TransactionReference { get; set; }
    public Guid? ProcessedBy { get; set; }
    public Employee? ProcessedByEmployee { get; set; }
    public Guid? PaidBy { get; set; }
    public Employee? PaidByEmployee { get; set; }
    public Guid? ApprovedBy { get; set; }
    public Employee? ApprovedByEmployee { get; set; }
    public string Currency { get; set; } = "MAD";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PayrollDetail> PayrollDetails { get; set; } = new List<PayrollDetail>();


}
