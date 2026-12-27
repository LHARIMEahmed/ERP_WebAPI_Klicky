using System;
using System.Security.Claims;
using System.Security.Principal;
using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Application.Authorization;
using ERP_WebAPI.Application.DTOs.Authentication;
using ERP_WebAPI.Application.Exceptions;
using ERP_WebAPI.Domain.Entites.Core;
using ERP_WebAPI.Infrastructure.Persistence;
using ERP_WebAPI.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERP_WebAPI.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IJwtService _jwtService;
    private readonly InitialDataSeeder _seeder;

    public IdentityService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IJwtService jwtService,
        InitialDataSeeder seeder
    )
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
        _seeder = seeder;
    }
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var userExist = await _userManager.FindByEmailAsync(email);
        if (userExist == null)
        {
            throw new BusinessException("Invalid email or password",401);
        }
        if (userExist.IsDeleted)
        {
            throw new BusinessException("Invalid email or password", 401);
        }

        if(await _userManager.IsLockedOutAsync(userExist))
        {
            throw new BusinessException("Account locked",403);
        }

        var validPassword = await _userManager.CheckPasswordAsync(userExist,request.Password);
        if (!validPassword)
        {
            await _userManager.AccessFailedAsync(userExist);
            throw new BusinessException("Invalid email or password",401);
        }

        await _userManager.ResetAccessFailedCountAsync(userExist);
        
        var roles = await _userManager.GetRolesAsync(userExist);
        var permissions = await GetPermissionsForRolesAsync(roles);
        var jwtToken = _jwtService.GenerateToken(userExist.Id,userExist.EntrepriseId,userExist.Email!,roles,permissions);

        return new AuthResponse(
            jwtToken.AccessToken,
            jwtToken.ExpiresAtUtc,
            userExist.Id,
            userExist.EntrepriseId,
            userExist.Email!,
            roles.ToArray(),
            permissions
        );
    }

    public async Task<AuthResponse> RegisterOwnerAsync(RegisterOwnerRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var userExist = await _userManager.FindByEmailAsync(email);
        if (userExist != null)
        {
            throw new BusinessException("This email is already registered.",409);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var entreprise = new Entreprise
            {
                LegalName = request.Company.LegalName.Trim(),
                CommercialName = request.Company.CommercialName?.Trim(),
                Address = request.Company.Address?.Trim(),
                TaxIdentifier = request.Company.TaxIdentifier?.Trim(),
                PhoneNumber = request.Company.PhoneNumber?.Trim(),
                IsActive = true,
                DateCreation = DateTime.UtcNow
            };

            _context.Add(entreprise);
            await _context.SaveChangesAsync(ct);
            await _seeder.SeedCompanyDataAsync(entreprise.Id);
            
            var branche = new Branche
            {
                EntrepriseId = entreprise.Id,
                Code = "MAIN",
                Name = "Branche Principale",
                IsActive = true
            };

            await _context.AddAsync(branche);
            await _context.SaveChangesAsync(ct);
            // Seed company roles
            await CompanyRoleSeeder.SeedCompanyRolesAsync(
                _roleManager,
                entreprise.Id,
                ct);


            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = email,
                UserName = email,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                EntrepriseId = entreprise.Id,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user,request.Password);
            if (!createResult.Succeeded)
            {
                throw new BusinessException("User creation failed",400);
            }

            var ownerRoleName = CompanyRoleSeeder.GetOwnerRoleName(entreprise.Id);
            var addToRoleResult = await _userManager.AddToRoleAsync(user,ownerRoleName);
            if (!addToRoleResult.Succeeded)
            {
                throw new BusinessException("Assigning Role To User Failed",400);
            }

            

            var roles = await _userManager.GetRolesAsync(user);
            var permissions = await GetPermissionsForRolesAsync(roles);
            var jwtToken = _jwtService.GenerateToken(user.Id,entreprise.Id,email,roles,permissions);
            await transaction.CommitAsync(ct);
            return new AuthResponse(
                jwtToken.AccessToken,
                jwtToken.ExpiresAtUtc,
                user.Id,
                entreprise.Id,
                email,
                roles.ToArray(),
                permissions
            );
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    private async Task<string[]> GetPermissionsForRolesAsync(IEnumerable<string> roleNames)
    {
        var permissionsSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach(var name in roleNames)
        {
            var role = await _roleManager.FindByNameAsync(name);
            if(role ==null)
                continue;
            
            var claims = await _roleManager.GetClaimsAsync(role);
            foreach(var claim in claims)
            {
                if(claim.Type == Permissions.ClaimType && !string.IsNullOrWhiteSpace(claim.Value))
                {
                    permissionsSet.Add(claim.Value);
                }
            }
        }
        return permissionsSet.ToArray();
    }
}
