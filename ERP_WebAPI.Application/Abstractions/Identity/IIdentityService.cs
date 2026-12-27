using System;
using ERP_WebAPI.Application.DTOs.Authentication;

namespace ERP_WebAPI.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<AuthResponse> RegisterOwnerAsync(RegisterOwnerRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
}
