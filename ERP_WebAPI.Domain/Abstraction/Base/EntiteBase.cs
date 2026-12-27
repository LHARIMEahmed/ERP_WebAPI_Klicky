using System;

namespace ERP_WebAPI.Domain.Abstraction.Base;

public class EntiteBase
{
    public int Id { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.Now;
    public DateTime? DateModification { get; set; }
    public bool IsDeleted { get; set; } = false;
}
