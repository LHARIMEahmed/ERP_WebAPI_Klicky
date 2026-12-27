using System;

namespace ERP_WebAPI.Domain.Enums.SalesEnums;

public enum SalesInvoiceStatus
{
        Draft = 1,
        Posted = 2,
        PartiallyDelivered = 3,
        Delivered = 4,
        Cancelled = 5
}
