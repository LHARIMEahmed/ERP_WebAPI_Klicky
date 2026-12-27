using System;
using ERP_WebAPI.Application.DTOs.HR;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Application.Abstractions.HR;

public interface IEmployeeService
{
    Task<EmployeeDetailResponse> CreateAsync(
        CreateEmployeeRequest dto,
        CancellationToken ct = default);

    Task<EmployeeDetailResponse> UpdateAsync(
        Guid id,
        UpdateEmployeeRequest dto,
        CancellationToken ct = default);

    Task UpdateStatusAsync(
        Guid id,
        EmployeeStatus status,
        CancellationToken ct = default);

    Task<EmployeeDetailResponse?> GetByIdAsync(
        Guid id,
        CancellationToken ct = default);

    Task<IEnumerable<EmployeeListResponse>> GetAllAsync(
        CancellationToken ct = default);
}
