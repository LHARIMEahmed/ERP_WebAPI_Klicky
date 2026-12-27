using System;
using ERP_WebAPI.Application.DTOs.Authentication;

namespace ERP_WebAPI.Application.Abstractions.Identity;

public interface IJwtService
{
    GeneratedToken GenerateToken(
        Guid userId,
        int? entrepriseId,
        string email,
        IEnumerable<string> roles,
        IEnumerable<string> permissions
    );
}
