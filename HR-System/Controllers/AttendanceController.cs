using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HR_System.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;

namespace HR_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class AttendanceController : ControllerBase
    {
        private readonly HrSystemContext _context;
        public AttendanceController(HrSystemContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAttendance()
        {
            var attendance = await _context.Attendances.ToListAsync();
            return Ok(attendance);
        }
    }
}
