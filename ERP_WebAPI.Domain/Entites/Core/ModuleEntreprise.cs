using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Core;

public class ModuleEntreprise : EntiteAuditable
{
    public int ModuleId { get; set; }
    public Module Module { get; set; } = default!;

    public int EntrepriseId { get; set; }
    public Entreprise Entreprise { get; set; } = default!;

    public bool IsActivated { get; set; } = true;
    public DateTime ActivationDate { get; set; } = DateTime.Now;
    public DateTime? DeactivationDate { get; set; }
}
