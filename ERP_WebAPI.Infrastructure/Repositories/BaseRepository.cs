using System;
using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ERP_WebAPI.Infrastructure.Repositories;

public abstract class BaseRepository<T> where T : class, IEntrepriseEntite
{
    protected readonly AppDbContext _context;

    protected BaseRepository(AppDbContext context)
    {
        _context = context;
    }

    protected DbSet<T> Set => _context.Set<T>();

    protected IQueryable<T> Query(int entrepriseId)
    {
        return Set.Where(e => e.EntrepriseId == entrepriseId);
    }

    public virtual Task<T?> GetByIdAsync(
        Guid id,
        int entrepriseId,
        CancellationToken ct = default)
    {
        return Query(entrepriseId)
            .FirstOrDefaultAsync(e => EF.Property<Guid>(e,"Id")==id, ct);
    }

    public virtual Task<List<T>> GetAllAsync(
        int entrepriseId,
        CancellationToken ct = default)
    {
        return Query(entrepriseId).AsNoTracking().ToListAsync(ct);
    }

    public virtual Task AddAsync(
        T entity,
        CancellationToken ct = default)
    {
        return Set.AddAsync(entity, ct).AsTask();
    }

    public virtual void Update(T entity)
    {
        Set.Update(entity);
    }
}
