using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Application.DTOs.HR;

public record class CreateEmployeeRequest
(
    string EmployeeCode,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime DateOfBirth,
    string? Address,
    string? RIB,
    string? BankName,
    string? CIN,
    Gender Gender,
    string Nationality,
    MaritalStatus MaritalStatus,
    DateTime HireDate,
    EmploymentType EmploymentType,
    string? AddressLine,
    string? City,
    string? Country,
    decimal? Salary,
    string Currency = "MAD",
    Guid PositionId = default,
    Guid DepartmentId = default,
    Guid? ManagerId = null
);
