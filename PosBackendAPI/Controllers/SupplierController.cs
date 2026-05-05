using Microsoft.AspNetCore.Mvc;
using PosBackendAPI.Data;
using PosBackendAPI.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PosBackendAPI.Controllers
{
    [ApiController]
    [Route("api/supplier")]
    public class SupplierController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SupplierController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Supplier model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // 🔹 Duplicate check (same phone OR email OR name)
                bool exists = _context.Suppliers.Any(s =>
                    s.SupplierName == model.SupplierName ||
                    s.Phone == model.Phone ||
                    s.Email == model.Email);

                if (exists)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Supplier already exists with same name or phone or email"
                    });
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                _context.Suppliers.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Supplier created successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // ✅ GET ALL
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var list = _context.Suppliers.ToList();
            return Ok(new { success = true, data = list });
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(x => x.Id == id);

            if (supplier == null)
                return NotFound(new { success = false, message = "Supplier not found" });

            return Ok(new { success = true, data = supplier });
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Supplier model)
        {
            var supplier = _context.Suppliers.FirstOrDefault(x => x.Id == id);

            if (supplier == null)
                return NotFound(new { success = false, message = "Supplier not found" });

            supplier.SupplierName = model.SupplierName;
            supplier.Email = model.Email;
            supplier.Phone = model.Phone;
            supplier.Address = model.Address;
            supplier.BookingDay = model.BookingDay;
            supplier.SupplyDay = model.SupplyDay;
            supplier.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Supplier updated successfully",
                data = supplier
            });
        }

        // ✅ DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(x => x.Id == id);

            if (supplier == null)
                return NotFound(new { success = false, message = "Supplier not found" });

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Supplier deleted successfully"
            });
        }
    }
}
