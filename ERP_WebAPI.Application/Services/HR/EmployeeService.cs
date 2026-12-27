using System;
using ERP_WebAPI.Application.Abstractions;
using ERP_WebAPI.Application.Abstractions.HR;
using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Application.DTOs.HR;
using ERP_WebAPI.Application.Exceptions;
using ERP_WebAPI.Domain.Abstraction.HR;
using ERP_WebAPI.Domain.Entites.HR;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Application.Services.HR;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeService(IEmployeeRepository repository,ICurrentUserService currentUser,IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    private int GetRequiredEntrepriseId()
    {
        return _currentUser.EntrepriseId
            ?? throw new UnauthorizedAccessException(
                "No company is associated with the current user.");
    }

    private Guid GetRequiredUserId()
    {
        return _currentUser.UserId
            ?? throw new UnauthorizedAccessException(
                "Utilisateur non authentifié.");
    }

    private async Task<Employee> GetValidEmployeeAsync(
        Guid id,
        int entrepriseId,
        CancellationToken ct)
    {
        return await _repository.GetByIdAsync(id, entrepriseId, ct)
            ?? throw new KeyNotFoundException("Employee not found.");
    }

    // CREATE
    public async Task<EmployeeDetailResponse> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken ct = default)
    {
        var entrepriseId = GetRequiredEntrepriseId();
        var userId = GetRequiredUserId();

        if (!string.IsNullOrWhiteSpace(request.CIN) &&
            await _repository.ExistsByEmployeeCINAsync(
                request.CIN, entrepriseId, ct))
        {
            throw new InvalidOperationException(
                "Employee CIN already exists.");
        }

        if (await _repository.ExistsByEmailAsync(
            request.Email, entrepriseId, ct))
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        if (request.DateOfBirth.Date > request.HireDate.Date)
            throw new InvalidOperationException(
                "Date of birth cannot be after hire date.");

        if (request.DateOfBirth.Date.AddYears(18) > request.HireDate.Date)
            throw new InvalidOperationException(
                "Employee must be at least 18 years old at hire date.");

        if (request.HireDate.Date > DateTime.UtcNow.Date)
            throw new InvalidOperationException(
                "Hire date cannot be in the future.");

        if (!await _repository.DepartmentExistsAsync(
            request.DepartmentId, entrepriseId, ct))
        {
            throw new BusinessException(
                "Selected department does not exist in your company.");
        }

        if (!await _repository.PositionBelongsToDepartmentAsync(
            request.PositionId, request.DepartmentId, entrepriseId, ct))
        {
            throw new BusinessException(
                "Selected position does not belong to the selected department.");
        }

        var now = DateTime.UtcNow;

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            EntrepriseId = entrepriseId,

            EmployeeCode = request.EmployeeCode.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Nationality = request.Nationality.Trim(),
            MaritalStatus = request.MaritalStatus,
            Address = NormalizeOptional(request.Address),
            AdressLine = NormalizeOptional(request.AddressLine),
            City = NormalizeOptional(request.City),
            Country = NormalizeOptional(request.Country),
            RIB = NormalizeOptional(request.RIB),
            BankName = NormalizeOptional(request.BankName),
            CIN = NormalizeOptional(request.CIN),
            HireDate = request.HireDate,
            EmploymentType = request.EmploymentType,
            Status = EmployeeStatus.Active,
            PositionId = request.PositionId,
            DepartmentId = request.DepartmentId,
            ManagerId = request.ManagerId,
            Salary = request.Salary,
            Currency = request.Currency.Trim(),
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = userId,
            UpdatedBy = userId
        };

        await _repository.AddAsync(employee, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDetailResponse(employee);
    }

    // GET ALL
    public async Task<IEnumerable<EmployeeListResponse>> GetAllAsync(
        CancellationToken ct = default)
    {
        var entrepriseId = GetRequiredEntrepriseId();

        var employees = await _repository.GetAllAsync(
            entrepriseId, ct);

        return employees.Select(MapToListResponse);
    }

    // GET BY ID
    public async Task<EmployeeDetailResponse?> GetByIdAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var entrepriseId = GetRequiredEntrepriseId();

        var employee = await _repository.GetByIdAsync(
            id, entrepriseId, ct);

        return employee is null
            ? null
            : MapToDetailResponse(employee);
    }

    // UPDATE
    public async Task<EmployeeDetailResponse> UpdateAsync(
        Guid id,
        UpdateEmployeeRequest request,
        CancellationToken ct = default)
    {
        var entrepriseId = GetRequiredEntrepriseId();
        var userId = GetRequiredUserId();

        var employee = await GetValidEmployeeAsync(
            id, entrepriseId, ct);

        if (employee.Email != request.Email.Trim() &&
            await _repository.ExistsByEmailAsync(
                request.Email, entrepriseId, ct))
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        if (request.DateOfBirth.Date > employee.HireDate.Date)
            throw new InvalidOperationException(
                "Date of birth cannot be after hire date.");

        if (request.DateOfBirth.Date.AddYears(18) > employee.HireDate.Date)
            throw new InvalidOperationException(
                "Employee must be at least 18 years old at hire date.");

        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Email = request.Email.Trim();
        employee.PhoneNumber = request.PhoneNumber.Trim();
        employee.DateOfBirth = request.DateOfBirth;

        // Map the other editable properties from UpdateEmployeeRequest here.

        employee.UpdatedAt = DateTime.UtcNow;
        employee.UpdatedBy = userId;

        // The entity is tracked by EF Core.
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDetailResponse(employee);
    }

    // UPDATE STATUS
    public async Task UpdateStatusAsync(
        Guid id,
        EmployeeStatus status,
        CancellationToken ct = default)
    {
        var entrepriseId = GetRequiredEntrepriseId();
        var userId = GetRequiredUserId();

        var employee = await GetValidEmployeeAsync(
            id, entrepriseId, ct);

        if (employee.Status == status)
            return;

        if (status == EmployeeStatus.Terminated)
        {
            if (DateTime.UtcNow.Date < employee.HireDate.Date)
                throw new InvalidOperationException(
                    "Termination date cannot be before hire date.");

            employee.TerminationDate = DateTime.UtcNow;
        }
        else
        {
            employee.TerminationDate = null;
        }

        employee.Status = status;
        employee.UpdatedAt = DateTime.UtcNow;
        employee.UpdatedBy = userId;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static EmployeeDetailResponse MapToDetailResponse(
        Employee employee)
    {
        return new EmployeeDetailResponse(
            employee.Id,
            employee.EmployeeCode,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.PhoneNumber,
            employee.DateOfBirth,
            employee.Address,
            employee.RIB,
            employee.BankName,
            employee.CIN,
            employee.Gender,
            employee.Nationality,
            employee.MaritalStatus,
            employee.HireDate,
            employee.TerminationDate,
            employee.Status,
            employee.EmploymentType,
            employee.AdressLine,
            employee.City,
            employee.Country,
            employee.Salary,
            employee.Currency,
            employee.PositionId,
            employee.Position?.Name ?? string.Empty,
            employee.DepartmentId,
            employee.Department?.Name ?? string.Empty,
            employee.ManagerId,
            employee.Manager is null
                ? null
                : $"{employee.Manager.FirstName} {employee.Manager.LastName}",
            employee.CreatedAt,
            employee.UpdatedAt
        );
    }

    private static EmployeeListResponse MapToListResponse(
        Employee employee)
    {
        return new EmployeeListResponse(
            employee.Id,
            employee.EmployeeCode,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.PhoneNumber,
            employee.Status,
            employee.EmploymentType,
            employee.Position?.Name ?? string.Empty,
            employee.Department?.Name ?? string.Empty,
            employee.HireDate
        );
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
