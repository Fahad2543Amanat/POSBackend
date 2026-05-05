using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PosBackendAPI.Controllers
{
    [ApiController]
    [Route("api/sellingtype")]
    public class SellingTypeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SellingTypeController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SellingType model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var inputName = model.SellingTypeName?.Trim();
                if (string.IsNullOrEmpty(inputName))
                    return BadRequest(new { success = false, message = "Selling Type Name is required" });

                var duplicate = await _context.SellingTypes
                    .AnyAsync(x => x.SellingTypeName.Trim() == inputName);

                if (duplicate)
                    return BadRequest(new { success = false, message = "Selling Type already exists" });

                model.SellingTypeName = inputName;
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                await _context.SellingTypes.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Selling Type created", data = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal Server Error", error = ex.Message });
            }
        }

        // ✅ GET ALL
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.SellingTypes
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.SellingTypeName,
                    Status = x.Status ? "Active" : "Inactive",
                    x.CreatedAt,
                    x.UpdatedAt
                })
                .ToListAsync();

            return Ok(new { success = true, data = list });
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SellingType model)
        {
            try
            {
                var st = await _context.SellingTypes.FirstOrDefaultAsync(x => x.Id == id);
                if (st == null)
                    return NotFound(new { success = false, message = "Not found" });

                var inputName = model.SellingTypeName?.Trim();
                if (string.IsNullOrEmpty(inputName))
                    return BadRequest(new { success = false, message = "Selling Type Name is required" });

                var duplicate = await _context.SellingTypes
                    .AnyAsync(x => x.Id != id && x.SellingTypeName.Trim() == inputName);

                if (duplicate)
                    return BadRequest(new { success = false, message = "Selling Type already exists" });

                st.SellingTypeName = inputName;
                st.Status = model.Status;
                st.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal Server Error", error = ex.Message });
            }
        }

        // ✅ DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var st = await _context.SellingTypes.FirstOrDefaultAsync(x => x.Id == id);
                if (st == null)
                    return NotFound(new { success = false, message = "Not found" });

                _context.SellingTypes.Remove(st);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal Server Error", error = ex.Message });
            }
        }

        // ✅ STATUS TOGGLE
        [HttpPatch("status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id)
        {
            try
            {
                var st = await _context.SellingTypes.FirstOrDefaultAsync(x => x.Id == id);
                if (st == null)
                    return NotFound(new { success = false, message = "Not found" });

                st.Status = !st.Status;
                st.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Status updated", status = st.Status });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal Server Error", error = ex.Message });
            }
        }
    }
}
