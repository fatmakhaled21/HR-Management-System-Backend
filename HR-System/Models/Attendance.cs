using System;
using System.Collections.Generic;

namespace HR_System.Models;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public TimeOnly CheckIn { get; set; }

    public TimeOnly CheckOut { get; set; }

    public string Status { get; set; } = null!;

    public int EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
