using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RolePermissionController(AppDbContext context)
        {
            _context = context;
        }

        // Assign multiple permissions to a role
        [HttpPost("assign")]
        public async Task<IActionResult> AssignPermissions([FromBody] AssignPermissionsModel model)
        {
            try
            {
                var role = await _context.Roles.FindAsync(model.RoleId);
                if (role == null)
                    return NotFound(new { message = "Role not found" });

                if (model.PermissionIds == null || !model.PermissionIds.Any())
                    return BadRequest(new { message = "No permissions provided" });

                // Fetch valid permissions from DB
                var validPermissionIds = await _context.Permissions
                    .Where(p => model.PermissionIds.Contains(p.Id))
                    .Select(p => p.Id)
                    .ToListAsync();

                if (!validPermissionIds.Any())
                    return BadRequest(new { message = "No valid permissions found" });

                // Fetch existing RolePermissions
                var existingPermissions = await _context.RolePermissions
                    .Where(rp => rp.RoleId == model.RoleId)
                    .Select(rp => rp.PermissionId)
                    .ToListAsync();

                // Only insert new permissions
                var newRolePermissions = validPermissionIds
                    .Where(pid => !existingPermissions.Contains(pid))
                    .Select(pid => new RolePermission
                    {
                        RoleId = model.RoleId,
                        PermissionId = pid
                    })
                    .ToList();

                if (!newRolePermissions.Any())
                    return Ok(new { message = "All permissions are already assigned to this role" });

                await _context.RolePermissions.AddRangeAsync(newRolePermissions);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Permissions assigned successfully",
                    assignedPermissions = newRolePermissions.Select(rp => rp.PermissionId).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        // Get permissions for a role
        [HttpGet("{roleId}")]
        public async Task<IActionResult> GetRolePermissions(int roleId)
        {
            try
            {
                var role = await _context.Roles.FindAsync(roleId);
                if (role == null)
                    return NotFound(new { message = "Role not found" });

                var permissions = await _context.RolePermissions
                    .Where(rp => rp.RoleId == roleId)
                    .Include(rp => rp.Permission)
                    .Select(rp => new
                    {
                        rp.PermissionId,
                        rp.Permission.PermissionName,
                        rp.Permission.PageName
                    })
                    .ToListAsync();

                return Ok(new
                {
                    roleId = roleId,
                    roleName = role.RoleName,
                    permissions = permissions
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // Remove permissions from a role
        [HttpPost("remove")]
        public async Task<IActionResult> RemovePermissions([FromBody] AssignPermissionsModel model)
        {
            try
            {
                var rolePermissions = await _context.RolePermissions
                    .Where(rp => rp.RoleId == model.RoleId && model.PermissionIds.Contains(rp.PermissionId))
                    .ToListAsync();

                if (!rolePermissions.Any())
                    return BadRequest(new { message = "No matching permissions found for removal" });

                _context.RolePermissions.RemoveRange(rolePermissions);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Permissions removed successfully",
                    removedPermissions = rolePermissions.Select(rp => rp.PermissionId).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    // Simple model for assigning permissions
    public class AssignPermissionsModel
    {
        public int RoleId { get; set; }
        public List<int> PermissionIds { get; set; }
    }
}