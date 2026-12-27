using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ERP_WebAPI.Application.Abstractions.Identity;
using Microsoft.AspNetCore.Http;
namespace ERP_WebAPI.Infrastructure.Identity;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _context;
    
    public CurrentUserService(IHttpContextAccessor context)
    {
        _context = context;
    }
    private ClaimsPrincipal? User => _context.HttpContext?.User;
    public Guid? UserId
    {
        get
        {
            var id = User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(id,out var result)? result : Guid.Empty;
        }
    }

    public int? EntrepriseId {
        get{
            var id = User?.FindFirstValue("EntrepriseId");
            return int.TryParse(id,out var result)? result : null;
        }
    }
}
