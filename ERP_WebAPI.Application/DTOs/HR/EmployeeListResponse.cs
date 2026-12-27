using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Application.DTOs.HR;

public record class EmployeeListResponse
(
    Guid Id,
    string EmployeeCode,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    EmployeeStatus Status,
    EmploymentType EmploymentType,
    string PositionName,
    string DepartmentName,
    DateTime HireDate
);
