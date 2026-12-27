using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.PurchaseEnums;

namespace ERP_WebAPI.Domain.Entites.Purchase;

public class DocumentSequence : EntiteAuditable, IEntrepriseEntite
{    
    public int EntrepriseId { get; set; }
    public DocumentType DocumentType { get; set; }
    public int YearMonth { get; set; }
    public int LastSequence { get; set; }
}
