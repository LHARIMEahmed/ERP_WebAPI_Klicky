using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Core;

public class Branche : EntiteAuditable, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public Entreprise Entreprise { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}
