using System;

namespace ERP_WebAPI.Application.DTOs.Authentication;

public record LoginRequest(
        string Email,
        string Password
    );
