using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RolesController(AppDbContext context)
        {
            _context = context;
        }

        // CREATE ROLE
        [HttpPost("create")]
        public async Task<IActionResult> CreateRole([FromBody] Role model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.RoleName))
                    return BadRequest(new { message = "RoleName is required" });

                // Check for duplicate role
                var exists = await _context.Roles.AnyAsync(r => r.RoleName.ToLower() == model.RoleName.ToLower());
                if (exists)
                    return BadRequest(new { message = "Role already exists" });

                var role = new Role
                {
                    RoleName = model.RoleName,
                    CreatedAt = DateTime.Now
                };

                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();

                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET ALL ROLES
        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var roles = await _context.Roles.ToListAsync();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // UPDATE ROLE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] Role model)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                    return NotFound(new { message = "Role not found" });

                if (string.IsNullOrWhiteSpace(model.RoleName))
                    return BadRequest(new { message = "RoleName is required" });

                // Check duplicate role name for other roles
                var exists = await _context.Roles.AnyAsync(r => r.RoleName.ToLower() == model.RoleName.ToLower() && r.Id != id);
                if (exists)
                    return BadRequest(new { message = "Another role with the same name already exists" });

                role.RoleName = model.RoleName;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Role updated successfully", role });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // DELETE ROLE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                    return NotFound(new { message = "Role not found" });

                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Role deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET ROLE BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                    return NotFound(new { message = "Role not found" });

                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}