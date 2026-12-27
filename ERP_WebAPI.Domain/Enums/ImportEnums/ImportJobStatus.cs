namespace ERP_WebAPI.Domain.Enums.ImportEnums;

public enum ImportJobStatus
{
    Processing = 1,
    Completed = 2,
    CompletedWithErrors = 3,
    Failed = 4,
    Cancelling = 5,
    Cancelled = 6,
    Pending = 7
}
