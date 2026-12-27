using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Core;

public class Module : EntiteBase
{
    public string Key { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<ModuleEntreprise> ModuleEntreprises { get; set; } = new List<ModuleEntreprise>();
}
