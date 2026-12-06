using System;
using System.Collections.Generic;

namespace HR_System.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Role { get; set; } = null!;

    public decimal Salary { get; set; }

    public DateOnly HireDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Leaf> Leaves { get; set; } = new List<Leaf>();

    public virtual User? User { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
