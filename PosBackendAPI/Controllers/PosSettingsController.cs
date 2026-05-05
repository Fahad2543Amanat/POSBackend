using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PosSettingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PosSettingsController(AppDbContext context)
        {
            _context = context;
        }

        // ===========================
        // 🔹 GET /api/PosSettings
        // Returns the current POS settings
        // ===========================
        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            try
            {
                var data = await _context.PosSettings.FirstOrDefaultAsync();
                if (data == null)
                    return Ok(new { success = true, message = "No settings found", data = new { termsAndConditions = "" } });

                return Ok(new { success = true, message = "Settings retrieved", data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error fetching settings", error = ex.Message });
            }
        }

        // ===========================
        // 🔹 POST /api/PosSettings
        // Create or update POS settings
        // ===========================
        [HttpPost]
        public async Task<IActionResult> SaveSettings([FromBody] PosSettings model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.TermsAndConditions))
                    return BadRequest(new { success = false, message = "Terms & Conditions are required" });

                var existing = await _context.PosSettings.FirstOrDefaultAsync();

                if (existing == null)
                {
                    var newData = new PosSettings
                    {
                        TermsAndConditions = model.TermsAndConditions,
                        CreatedAt = DateTime.Now
                    };
                    await _context.PosSettings.AddAsync(newData);
                    await _context.SaveChangesAsync();

                    return Ok(new { success = true, message = "Settings created successfully", data = newData });
                }
                else
                {
                    existing.TermsAndConditions = model.TermsAndConditions;
                    existing.UpdatedAt = DateTime.Now;
                    await _context.SaveChangesAsync();

                    return Ok(new { success = true, message = "Settings updated successfully", data = existing });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error saving settings", error = ex.Message });
            }
        }

        // ===========================
        // 🔹 DELETE /api/PosSettings
        // Delete the POS settings (optional)
        // ===========================
        [HttpDelete]
        public async Task<IActionResult> DeleteSettings()
        {
            try
            {
                var existing = await _context.PosSettings.FirstOrDefaultAsync();
                if (existing == null)
                    return NotFound(new { success = false, message = "No settings found to delete" });

                _context.PosSettings.Remove(existing);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Settings deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error deleting settings", error = ex.Message });
            }
        }
    }
}