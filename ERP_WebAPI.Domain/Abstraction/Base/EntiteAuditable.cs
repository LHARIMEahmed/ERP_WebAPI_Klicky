using System;
using System.ComponentModel.DataAnnotations;

namespace ERP_WebAPI.Domain.Abstraction.Base;

public class EntiteAuditable : EntiteBase
{
    public Guid CreatedByUserId { get; set; } 
    public Guid? ModifiedByUserId { get; set; }
    public Guid? DeletedByUserId { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; }
}
