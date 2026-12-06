using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HR_System.Models;
using HR_System.DTOs;
using Microsoft.AspNetCore.Authorization;


namespace HR_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class LeavesController : ControllerBase
    {
        private readonly HrSystemContext _context;

        public LeavesController(HrSystemContext context)
        {
            _context = context;
        }

        // GET: api/Leaves
        [Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Leaf>>> GetLeaves()
        {
            return await _context.Leaves.ToListAsync();
        }

        // GET: api/Leaves/5
        [Authorize(Roles = "Admin,HR")]
        [HttpGet("{id}")]
        public async Task<ActionResult<Leaf>> GetLeaf(int id)
        {
            var leaf = await _context.Leaves.FindAsync(id);

            if (leaf == null)
            {
                return NotFound();
            }

            return leaf;
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateLeaveStatus(
     int id,
     [FromBody] UpdateLeaveStatusDto dto)
        {
            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                return BadRequest("Invalid leave status");
            }

            var leave = await _context.Leaves.FindAsync(id);

            if (leave == null)
            {
                return NotFound("Leave not found");
            }
            if (leave.Status != "Pending")
            {
                return Conflict("Leave request has already been processed");
            }
            leave.Status = dto.Status;

            await _context.SaveChangesAsync();

            return Ok(leave);
        }

        // DELETE: api/Leaves/5
        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeaf(int id)
        {
            var leaf = await _context.Leaves.FindAsync(id);
            if (leaf == null)
            {
                return NotFound();
            }

            _context.Leaves.Remove(leaf);
            await _context.SaveChangesAsync();

            return NoContent();
        }

      
    }
}
