using System;

namespace ERP_WebAPI.Application.DTOs.Authentication;

public record RegisterOwnerRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        CompanyOnboardingRequest Company
    );
