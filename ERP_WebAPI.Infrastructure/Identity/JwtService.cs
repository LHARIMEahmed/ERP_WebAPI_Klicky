using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Application.DTOs.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ERP_WebAPI.Infrastructure.Identity;

public class JwtService : IJwtService
{
    private readonly JWTSettings _settings;

    public JwtService(IOptions<JWTSettings> options)
    {
        _settings = options.Value;
    }
    public GeneratedToken GenerateToken(Guid userId, int? entrepriseId, string email, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
        };

        if (entrepriseId.HasValue)
        {
            claims.Add(new Claim("EntrepriseId", entrepriseId.Value.ToString()));
        }

        foreach(var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role,role));
        }

        foreach(var permission in permissions)
        {
            claims.Add(new Claim("permission",permission));
        }

        var expiresAt = DateTime.UtcNow.AddHours(_settings.ExpirationInHours);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        // convert the token to string
        var stringToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new GeneratedToken(
            stringToken,
            expiresAt
        );
    }
}
