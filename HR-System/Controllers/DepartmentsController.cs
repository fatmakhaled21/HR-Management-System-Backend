using HR_System.DTOs;
using HR_System.Models;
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

    public class DepartmentsController : ControllerBase
    {
        private readonly HrSystemContext _context;
        public DepartmentsController(HrSystemContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments.ToListAsync();
            return Ok(departments);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddDepartments([FromBody] CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name,
            };
            var departmentExists = await _context.Departments
                .AnyAsync(d => d.Name == dto.Name);
            if (departmentExists)
            {
                return Conflict("Department already exists");
            }
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return Ok(department);
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDepartmentsForDropDown()
        {
            var departments = await _context.Departments
        .Select(d => new
        {
            id = d.DepartmentsId,
            name = d.Name
        })
        .ToListAsync();

            return Ok(departments);
        }
    }

}
