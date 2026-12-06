using System.ComponentModel.DataAnnotations;

namespace HR_System.DTOs
{
    public class CreateEmployeeDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        public string Role { get; set; }
        public decimal Salary { get; set; }
        public DateOnly HireDate { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
