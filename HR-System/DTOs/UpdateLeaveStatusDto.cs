using System.ComponentModel.DataAnnotations;

namespace HR_System.DTOs;

public class UpdateLeaveStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
