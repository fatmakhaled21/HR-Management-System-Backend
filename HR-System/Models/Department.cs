using System;
using System.Collections.Generic;

namespace HR_System.Models;

public partial class Department
{
    public int DepartmentsId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
