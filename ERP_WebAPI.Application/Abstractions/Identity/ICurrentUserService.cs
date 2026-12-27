using System;

namespace ERP_WebAPI.Application.Abstractions.Identity;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    int? EntrepriseId { get; }
}
