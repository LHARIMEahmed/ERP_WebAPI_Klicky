using System;

namespace ERP_WebAPI.Infrastructure.Identity;

public class JWTSettings
{
    public string SecretKey { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int ExpirationInHours { get; set; }
}
