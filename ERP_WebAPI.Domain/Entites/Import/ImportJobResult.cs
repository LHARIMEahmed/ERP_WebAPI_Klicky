using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Enums.ImportEnums;

namespace ERP_WebAPI.Domain.Entites.Import;

public class ImportJobResult : EntiteBase
{
    public int ImportJobId { get; set; }

    public int RowNumber { get; set; }

    public ImportRowStatus Status { get; set; }

    public string? ErrorMessage { get; set; }

    public string? RawData { get; set; }

    public ImportJob ImportJob { get; set; } = null!;
}
