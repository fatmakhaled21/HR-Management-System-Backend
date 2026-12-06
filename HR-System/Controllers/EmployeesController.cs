using HR_System.DTOs;
using HR_System.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace HR_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly HrSystemContext _context;
        public EmployeesController(HrSystemContext context)
        {
            _context = context;
        }

        [Authorize(Roles ="Admin,HR")]
        [HttpGet]
        public async Task<IActionResult>GetEmployees()
        {
            var employee = await _context.Employees.ToListAsync();
            return Ok(employee);
        }

        [Authorize(Roles ="Admin,HR")]
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] CreateEmployeeDto dto)
        {
            var emailExists = await _context.Employees
                .AnyAsync(e => e.Email == dto.Email);

            if (emailExists)
            {
                return Conflict("Email already exists");
            }
            if(dto.Salary <= 0)
            {
                return BadRequest("Salary must be a positive value");
            }
            if (dto.HireDate == default)
            {
                return BadRequest("Hire date is required");
            }
            if (dto.HireDate > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("Hire date cannot be in the future");
            }
            if (dto.Status != "Active" && dto.Status != "Inactive")
            {
                return BadRequest("Invalid employee status");
            }
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Role = dto.Role,
                Salary = dto.Salary,
                HireDate = dto.HireDate,
                Status = dto.Status
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return Ok(employee);
        }

        [Authorize(Roles ="Admin,HR")]
        [HttpGet("{id}")]
        public async Task<IActionResult>GetEmployeeById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id}")]
        public async Task<IActionResult>DeleteEmployeeByID(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult>UpdateEmployee(int id, [FromBody] UpdateEmployeeDto updated)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            if(updated.Name != null)
            {
                employee.Name = updated.Name;
            }
            if (updated.Email != null)
            {
                var emailExists = await _context.Employees
                    .AnyAsync(e => e.Email == updated.Email
                                && e.EmployeeId != id);

                if (emailExists)
                {
                    return Conflict("Email already exists");
                }

                employee.Email = updated.Email;
            }
            if(updated.Phone != null)
            {
                employee.Phone = updated.Phone;
            }
            if(updated.Role != null)
            {
                employee.Role = updated.Role;
            }
            if(updated.Salary.HasValue)
            {
                if(updated.Salary.Value <= 0)
                {
                    return BadRequest("Salary must be a positive value");
                }
                employee.Salary = updated.Salary.Value;
            }
            if(updated.HireDate.HasValue)
            {
                if (updated.HireDate.Value == default)
                {
                    return BadRequest("Invalid hire date");
                }

                if (updated.HireDate.Value > DateOnly.FromDateTime(DateTime.Today))
                {
                    return BadRequest("Hire date cannot be in the future");
                }
                employee.HireDate = updated.HireDate.Value;
            }
            if(updated.Status != null)
            {
                if (updated.Status != "Active" && updated.Status != "Inactive")
                {
                    return BadRequest("Invalid employee status");
                }
                employee.Status = updated.Status;
            }
            await _context.SaveChangesAsync();
            return Ok(employee);
        }
    }
}
