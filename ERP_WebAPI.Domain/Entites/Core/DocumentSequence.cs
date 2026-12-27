using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Core;

public class DocumentSequence : IEntrepriseEntite
{
    public int Id {get; set; }
    public int EntrepriseId { get; set; }
    public string DocumentType { get; set; } = default!;
    public string YearMonth { get; set; } = default!;
    public int LastSequence { get; set; }  = 0;
}
