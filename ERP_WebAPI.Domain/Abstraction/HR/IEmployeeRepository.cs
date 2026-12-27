using System;
using ERP_WebAPI.Domain.Entites.HR;

namespace ERP_WebAPI.Domain.Abstraction.HR;

public interface IEmployeeRepository
{
    Task AddAsync(Employee employee, CancellationToken ct = default);

    Task<List<Employee>> GetAllAsync(
        int entrepriseId,
        CancellationToken ct = default);

    Task<Employee?> GetByIdAsync(
        Guid id,
        int entrepriseId,
        CancellationToken ct = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        int entrepriseId,
        CancellationToken ct = default);

    Task<bool> ExistsByEmployeeCINAsync(
        string cin,
        int entrepriseId,
        CancellationToken ct = default);

    void Update(Employee employee);

    Task<bool> DepartmentExistsAsync(
        Guid departmentId,
        int entrepriseId,
        CancellationToken ct = default);

    Task<bool> PositionBelongsToDepartmentAsync(
        Guid positionId,
        Guid departmentId,
        int entrepriseId,
        CancellationToken ct = default);
}
