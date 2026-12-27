using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.ImportEnums;

namespace ERP_WebAPI.Domain.Entites.Import;

public class ImportJob : EntiteAuditable, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public ImportEntityType ImportEntityType { get; set; } 
    public string FileName { get; set; } = string.Empty;
    public string? FileStorageKey { get; set; }
    public string? IdempotencyKey { get; set; }
    public ImportJobStatus Status { get; set; }
    public int TotalRows { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? ErrorSummary { get; set; }
    public ICollection<ImportJobResult> Results { get; set; } = new List<ImportJobResult>();
}
