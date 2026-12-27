using System;

namespace ERP_WebAPI.Application.DTOs.Authentication;

public record CompanyOnboardingRequest(
        string LegalName,
        string? TaxIdentifier,
        string? CommercialName,
        string? Address,
        string? PhoneNumber
    );
