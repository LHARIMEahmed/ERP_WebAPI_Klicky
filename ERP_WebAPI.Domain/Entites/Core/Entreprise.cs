using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Core;

public class Entreprise : EntiteAuditable
{
    public string LegalName { get; set; }
    public string? CommercialName { get; set; }
    public string? TaxIdentifier { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public ICollection<ModuleEntreprise> ModuleEntreprises { get; set; } = new List<ModuleEntreprise>();
}
