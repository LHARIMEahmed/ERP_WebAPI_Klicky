using System;

namespace ERP_WebAPI.Application.DTOs.Authentication;

public record AuthResponse(
        string AccessToken,
        DateTime ExpiresAtUtc,
        Guid UserId,
        int? EntrepriseId,
        string Email,
        string[] Roles,
        string[] Permissions
    );
