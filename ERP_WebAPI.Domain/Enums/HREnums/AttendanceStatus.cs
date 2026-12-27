using System;

namespace ERP_WebAPI.Domain.Enums.HREnums;

public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    Late = 3,
    Holiday = 4,
    weekend = 5,
    OnLeave = 4
}
