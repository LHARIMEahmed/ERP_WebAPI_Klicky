using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Application.DTOs.HR;

public record class EmployeeDetailResponse
(
    Guid Id,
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
    DateTime? TerminationDate,
    EmployeeStatus Status,
    EmploymentType EmploymentType,
    string? AddressLine,
    string? City,
    string? Country,
    decimal? Salary,
    string Currency,
    Guid PositionId,
    string PositionName,
    Guid DepartmentId,
    string DepartmentName,
    Guid? ManagerId,
    string? ManagerName,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
