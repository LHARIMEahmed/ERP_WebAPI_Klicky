using System;
using ERP_WebAPI.Domain.Entites.Core;
using Microsoft.AspNetCore.Identity;

namespace ERP_WebAPI.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public int? EntrepriseId { get; set; }
    public Entreprise? Entreprise { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedById { get; set; }
    public ApplicationUser? DeletedBy { get; set; }
}
