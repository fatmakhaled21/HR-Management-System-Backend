using HR_System.Models;
using System.ComponentModel.DataAnnotations;

namespace HR_System.DTOs
{
    public class CreateDepartmentDto
    {
        [Required]
        public string Name { get; set; } = null!;
    }
}
