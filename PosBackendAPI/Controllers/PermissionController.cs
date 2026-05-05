using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PermissionController(AppDbContext context)
        {
            _context = context;
        }

        // Create new permission
        [HttpPost("create")]
        public async Task<IActionResult> CreatePermission([FromBody] Permission model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.PermissionName))
                    return BadRequest(new { message = "Permission name is required" });

                // Check for duplicate
                var exists = await _context.Permissions
                    .AnyAsync(p => p.PermissionName.ToLower() == model.PermissionName.ToLower());
                if (exists)
                    return BadRequest(new { message = "Permission already exists" });

                model.PermissionName = model.PermissionName.Trim();
                model.PageName = model.PageName?.Trim();

                await _context.Permissions.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Permission created successfully", data = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // Get all permissions
        [HttpGet]
        public async Task<IActionResult> GetPermissions()
        {
            try
            {
                var permissions = await _context.Permissions.ToListAsync();
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // Get permission by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermission(int id)
        {
            try
            {
                var permission = await _context.Permissions.FindAsync(id);
                if (permission == null)
                    return NotFound(new { message = "Permission not found" });

                return Ok(permission);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // Update permission
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdatePermission(int id, [FromBody] Permission model)
        {
            try
            {
                var permission = await _context.Permissions.FindAsync(id);
                if (permission == null)
                    return NotFound(new { message = "Permission not found" });

                if (!string.IsNullOrWhiteSpace(model.PermissionName))
                    permission.PermissionName = model.PermissionName.Trim();

                if (!string.IsNullOrWhiteSpace(model.PageName))
                    permission.PageName = model.PageName.Trim();

                await _context.SaveChangesAsync();

                return Ok(new { message = "Permission updated successfully", data = permission });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // Delete permission
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePermission(int id)
        {
            try
            {
                var permission = await _context.Permissions.FindAsync(id);
                if (permission == null)
                    return NotFound(new { message = "Permission not found" });

                _context.Permissions.Remove(permission);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Permission deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}