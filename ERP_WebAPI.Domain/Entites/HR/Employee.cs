using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.HR;

public class Employee : IEntrepriseEntite
{
    public Guid Id { get; set; }
    public int EntrepriseId { get ; set; }
    public string EmployeeCode { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? RIB { get; set;}
    public string? BankName { get; set;}
    public string? CIN { get; set;}
    public Gender Gender { get; set; }
    public string Nationality { get; set; } = default!;
    public MaritalStatus MaritalStatus { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;

    public string? AdressLine { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public decimal? Salary { get; set; }
    public string Currency { get; set; } = "MAD";
    public string? ProfileImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Guid CreatedBy { get; set; }
    public Guid UpdatedBy { get; set; }

    public Guid PositionId { get; set; }
    public Position Position { get; set; } = default!;
    public Guid DepartmentId { get; set; }
    public Departement Department { get; set; } = default!;
    public Guid? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    public ICollection<EmployeeDocument> EmployeeDocuments { get; set; } = new List<EmployeeDocument>();
    public ICollection<EmployeeLeave> EmployeeLeaves { get; set; } = new List<EmployeeLeave>();
    public ICollection<Attendance> EmployeeAttendances { get; set; } = new List<Attendance>();
    public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();

}
