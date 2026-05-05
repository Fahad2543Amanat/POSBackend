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
    [Route("api/warehouse")]
    public class WarehouseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WarehouseController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Warehouse model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var inputName = model.WarehouseName.Trim();

            var duplicate = await _context.Warehouses
                .AnyAsync(x => x.WarehouseName.Trim() == inputName);

            if (duplicate)
                return BadRequest(new { success = false, message = "Warehouse already exists" });

            model.WarehouseName = inputName;
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;

            await _context.Warehouses.AddAsync(model);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Warehouse created", data = model });
        }

        // ✅ GET ALL
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Warehouses
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.WarehouseName,
                    x.Status,
                    x.CreatedAt,
                    x.UpdatedAt
                })
                .ToListAsync();

            return Ok(new { success = true, data = list });
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Warehouse model)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
            if (warehouse == null)
                return NotFound(new { success = false, message = "Not found" });

            var inputName = model.WarehouseName.Trim();
            var duplicate = await _context.Warehouses
                .AnyAsync(x => x.Id != id && x.WarehouseName.Trim() == inputName);

            if (duplicate)
                return BadRequest(new { success = false, message = "Warehouse already exists" });

            warehouse.WarehouseName = inputName;
            warehouse.Status = model.Status;
            warehouse.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Updated successfully" });
        }

        // ✅ DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
            if (warehouse == null)
                return NotFound(new { success = false, message = "Not found" });

            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Deleted successfully" });
        }

        // ✅ STATUS TOGGLE
        [HttpPatch("status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
            if (warehouse == null)
                return NotFound(new { success = false, message = "Not found" });

            warehouse.Status = !warehouse.Status;
            warehouse.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Status updated", status = warehouse.Status });
        }
    }
}
