using System.ComponentModel.DataAnnotations;
namespace HR_System.DTOs;

public class UpdateEmployeeDto
{
    public string? Name { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    [Phone]
    public string? Phone { get; set; }
    public string? Role { get; set; }
    public decimal? Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string? Status { get; set; }
}
