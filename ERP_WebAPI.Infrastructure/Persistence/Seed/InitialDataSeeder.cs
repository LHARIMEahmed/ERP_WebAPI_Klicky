using System;
using ERP_WebAPI.Domain.Entites.Core;
using ERP_WebAPI.Domain.Entites.Expenses;
using ERP_WebAPI.Domain.Entites.HR;
using ERP_WebAPI.Domain.Enums.HREnums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERP_WebAPI.Infrastructure.Persistence.Seed;

public class InitialDataSeeder
{
    private readonly AppDbContext _context;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public InitialDataSeeder(
        AppDbContext context,
        RoleManager<IdentityRole<Guid>> roleManager
    )
    {
        _context = context;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        //To make sure the db exists
        await _context.Database.MigrateAsync();

        await SeedModulesAsync();

        await SeedRolesAsync();
    }

    public async Task SeedModulesAsync()
    {
        var modules = new List<Module>
        {
            new()
            {
                Key = "SALES",
                Name = "Sales",
                Description = "Sales management module",
                IsActive = true
            },
            new()
            {
                Key = "INVENTORY",
                Name = "Inventory",
                Description = "Inventory management module",
                IsActive = true
            },
            new()
            {
                Key = "PURCHASING",
                Name = "Purchasing",
                Description = "Purchasing and suppliers module",
                IsActive = true
            },
            new()
            {
                Key = "CONTACTS",
                Name = "Contacts",
                Description = "Contacts management module",
                IsActive = true
            },
            new()
            {
                Key = "EXPENSES",
                Name = "Expenses",
                Description = "Expenses management module",
                IsActive = true
            },
            new()
            {
                Key = "HR",
                Name = "Human Resources",
                Description = "Human resources management module",
                IsActive = true
            },
            new()
            {
                Key = "CRM",
                Name = "CRM",
                Description = "Customer relationship management module",
                IsActive = true
            },
            new()
            {
                Key = "DASHBOARD",
                Name = "Dashboard",
                Description = "System analysis and statistics",
                IsActive = true
            }
        };

        var existingKeys = await _context.Modules
            .Select(m => m.Key)
            .ToListAsync();
        
        var newModules = modules
            .Where(m => !existingKeys.Contains(m.Key))
            .ToList();

        if(newModules.Count > 0)
        {
            await _context.Modules.AddRangeAsync(newModules);
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedRolesAsync()
    {
        var roles = new[]
        {
            "SuperAdmin"
        };

        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(
                    new IdentityRole<Guid>
                    {
                        Id = Guid.NewGuid(),
                        Name = role,
                        NormalizedName = role.ToUpperInvariant()
                    }
                );
            }
        }
    }

    public async Task SeedCompanyDataAsync(int entrepriseId)
    {
        await SeedDefaultExpenseCategoriesAsync(entrepriseId);

        // Les départements doivent exister avant les postes
        await SeedDepartmentAsync(entrepriseId);

        // Les postes dépendent des départements
        await SeedPositionsAsync(entrepriseId);
    }
    public async Task SeedDefaultExpenseCategoriesAsync(int entrepriseId)
    {
        var defaultCategories = new[]
        {
            "Rent",
            "Software",
            "Marketing",
            "Supplies",
            "Meals",
            "Utilities",
            "Travel",
            "Other"
        };

        var existingNames = await _context.ExpenseCategories
            .Where(c => c.EntrepriseId == entrepriseId )
            .Select(c => c.Name)
            .ToListAsync();

        var newCategories = defaultCategories
            .Where(name => !existingNames.Contains(name))
            .Select(name => new ExpenseCategory
            {
                EntrepriseId = entrepriseId,
                Name = name,
                IsDeleted = false
            })
            .ToList();

        if (newCategories.Count > 0)
        {
            await _context.ExpenseCategories.AddRangeAsync(newCategories);
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedDepartmentAsync(int entrepriseId)
    {
        var defaultDepartments = new[]
        {
            new { Code = "HR", Name = "Human Resources", Description = "Human Resources Department" },
            new { Code = "IT", Name = "Information Technology", Description = "IT Department" },
            new { Code = "FIN", Name = "Finance", Description = "Finance Department" },
            new { Code = "SALES", Name = "Sales", Description = "Sales Department" },
            new { Code = "MKT", Name = "Marketing", Description = "Marketing Department" },
            new { Code = "OPS", Name = "Operations", Description = "Operations Department" },
            new { Code = "ADMIN", Name = "Administration", Description = "Administration Department" }
        };

        var existingCodes = await _context.Departements
            .Where(d => d.EntrepriseId == entrepriseId)
            .Select(d => d.Code)
            .ToListAsync();

        var newDepartments = defaultDepartments
            .Where(d => !existingCodes.Contains(d.Code))
            .Select(d => new Departement
            {
                EntrepriseId = entrepriseId,
                Code = d.Code,
                Name = d.Name,
                Description = d.Description,
                IsActive = true
            })
            .ToList();

        if (newDepartments.Count > 0)
        {
            await _context.Departements.AddRangeAsync(newDepartments);
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedPositionsAsync(int entrepriseId)
    {
        var departments = await _context.Departements
            .Where(d => d.EntrepriseId == entrepriseId)
            .ToDictionaryAsync(d => d.Code, d => d.Id);

        var defaultPositions = new[]
        {
            new
            {
                Code = "HRM",
                Title = "HR Manager",
                Description = "Manages HR operations",
                DepartmentCode = "HR",
                Level = PositionLevel.Manager,
                MinSalary = 8000m,
                MaxSalary = 12000m
            },
            new
            {
                Code = "HRSP",
                Title = "HR Specialist",
                Description = "Handles HR activities",
                DepartmentCode = "HR",
                Level = PositionLevel.MidLevel,
                MinSalary = 5000m,
                MaxSalary = 8000m
            },
            new
            {
                Code = "ITM",
                Title = "IT Manager",
                Description = "Manages IT operations",
                DepartmentCode = "IT",
                Level = PositionLevel.Manager,
                MinSalary = 10000m,
                MaxSalary = 15000m
            },
            new
            {
                Code = "DEV",
                Title = "Software Developer",
                Description = "Develops software applications",
                DepartmentCode = "IT",
                Level = PositionLevel.MidLevel,
                MinSalary = 6000m,
                MaxSalary = 10000m
            },
            new
            {
                Code = "ACC",
                Title = "Accountant",
                Description = "Handles financial records",
                DepartmentCode = "FIN",
                Level = PositionLevel.MidLevel,
                MinSalary = 5000m,
                MaxSalary = 8000m
            },
            new
            {
                Code = "SM",
                Title = "Sales Manager",
                Description = "Manages sales operations",
                DepartmentCode = "SALES",
                Level = PositionLevel.Manager,
                MinSalary = 8000m,
                MaxSalary = 12000m
            },
            new
            {
                Code = "SE",
                Title = "Sales Executive",
                Description = "Handles customer sales",
                DepartmentCode = "SALES",
                Level = PositionLevel.Junior,
                MinSalary = 4000m,
                MaxSalary = 6500m
            },
            new
            {
                Code = "OM",
                Title = "Operations Manager",
                Description = "Manages daily operations",
                DepartmentCode = "OPS",
                Level = PositionLevel.Manager,
                MinSalary = 9000m,
                MaxSalary = 13000m
            }
        };

        var existingCodes = await _context.JobPositions
            .Where(p => p.EntrepriseId == entrepriseId)
            .Select(p => p.Code)
            .ToListAsync();

        var newPositions = defaultPositions
            .Where(p => !existingCodes.Contains(p.Code))
            .Where(p => departments.ContainsKey(p.DepartmentCode))
            .Select(p => new Position
            {
                EntrepriseId = entrepriseId,
                Code = p.Code,
                Name = p.Title,
                Description = p.Description,
                DepartementId = departments[p.DepartmentCode],
                Level = p.Level,
                IsActive = true
            })
            .ToList();

        if (newPositions.Count > 0)
        {
            await _context.JobPositions.AddRangeAsync(newPositions);
            await _context.SaveChangesAsync();
        }
    }
}
