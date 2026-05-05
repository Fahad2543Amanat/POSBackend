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
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Employee model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);


                // Duplicate check (Phone OR CNIC)
                bool exists = _context.Employees.Any(e =>
                    e.Phone == model.Phone || e.CNIC == model.CNIC);

                if (exists)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Employee with same phone or CNIC already exists"
                    });
                }

                // 🔹 Store check
                if (model.StoreId.HasValue)
                {
                    bool storeExists = _context.Stores.Any(s => s.Id == model.StoreId.Value);
                    if (!storeExists)
                        return BadRequest(new { success = false, message = "Invalid Store" });
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                _context.Employees.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Employee created successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        // ✅ GET ALL
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var list = _context.Employees
                               .Include(e => e.Store) // include store info
                               .ToList();
            return Ok(new { success = true, data = list });
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _context.Employees
                                   .Include(e => e.Store)
                                   .FirstOrDefault(x => x.Id == id);

            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            return Ok(new { success = true, data = employee });
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee model)
        {
            var employee = _context.Employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            // ✅ Store check
            if (model.StoreId.HasValue)
            {
                bool storeExists = _context.Stores.Any(s => s.Id == model.StoreId.Value);
                if (!storeExists)
                    return BadRequest(new { success = false, message = "Invalid Store" });
            }

            employee.EmployeeName = model.EmployeeName;
            employee.Phone = model.Phone;
            employee.Email = model.Email;
            employee.CNIC = model.CNIC;
            employee.Designation = model.Designation;
            employee.Salary = model.Salary;
            employee.JoiningDate = model.JoiningDate;
            employee.Address = model.Address;
            employee.Status = model.Status;
            employee.SalaryDate = model.SalaryDate;

            // ✅ Update Store
            employee.StoreId = model.StoreId;
            employee.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Employee updated successfully",
                data = employee
            });
        }

        // ✅ DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Employee deleted successfully"
            });
        }
    }
}