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
    [Route("api/store")]
    public class StoreController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StoreController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Store model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var inputName = model.StoreName?.Trim();
                if (string.IsNullOrEmpty(inputName))
                    return BadRequest(new { success = false, message = "Store name is required" });

                var duplicate = await _context.Stores
                    .AnyAsync(x => x.StoreName.Trim() == inputName);

                if (duplicate)
                    return BadRequest(new { success = false, message = "Store already exists" });

                model.StoreName = inputName;
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                await _context.Stores.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Store created", data = model });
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
            var list = await _context.Stores
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.StoreName,
                    x.Status,
                    x.CreatedAt,
                    x.UpdatedAt
                })
                .ToListAsync();

            return Ok(new { success = true, data = list });
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Store model)
        {
            try
            {
                var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
                if (store == null)
                    return NotFound(new { success = false, message = "Not found" });

                var inputName = model.StoreName?.Trim();
                if (string.IsNullOrEmpty(inputName))
                    return BadRequest(new { success = false, message = "Store name is required" });

                var duplicate = await _context.Stores
                    .AnyAsync(x => x.Id != id && x.StoreName.Trim() == inputName);

                if (duplicate)
                    return BadRequest(new { success = false, message = "Store already exists" });

                store.StoreName = inputName;
                store.Status = model.Status;
                store.UpdatedAt = DateTime.Now;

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
                var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
                if (store == null)
                    return NotFound(new { success = false, message = "Not found" });

                _context.Stores.Remove(store);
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
                var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
                if (store == null)
                    return NotFound(new { success = false, message = "Not found" });

                store.Status = !store.Status;
                store.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Status updated", status = store.Status });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal Server Error", error = ex.Message });
            }
        }
    }
}
