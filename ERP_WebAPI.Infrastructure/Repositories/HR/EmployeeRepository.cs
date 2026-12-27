using System;
using ERP_WebAPI.Domain.Abstraction.HR;
using ERP_WebAPI.Domain.Entites.HR;
using ERP_WebAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ERP_WebAPI.Infrastructure.Repositories.HR;

public class EmployeeRepository
    : BaseRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        int entrepriseId,
        CancellationToken ct = default)
    {
        return await Query(entrepriseId)
            .AnyAsync(e => e.Email == email.Trim(), ct);
    }

    public async Task<bool> ExistsByEmployeeCINAsync(
        string cin,
        int entrepriseId,
        CancellationToken ct = default)
    {
        return await Query(entrepriseId)
            .AnyAsync(e => e.CIN == cin.Trim(), ct);
    }
}