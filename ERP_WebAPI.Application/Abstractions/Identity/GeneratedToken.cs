using System;

namespace ERP_WebAPI.Application.Abstractions.Identity;

public record GeneratedToken(
    string AccessToken,
    DateTime ExpiresAtUtc
);
