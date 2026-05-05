using Microsoft.AspNetCore.Mvc;
using PosBackendAPI.Data;
using PosBackendAPI.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PosBackendAPI.Controllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 Create new category
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Category model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { success = false, errors });
            }

            try
            {

                // 🔹 Check for duplicate category name (case-insensitive)
                bool exists = _context.Categories
                    .Any(c => c.CategoryName.ToLower() == model.CategoryName.ToLower());

                if (exists)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"Category '{model.CategoryName}' already exists"
                    });
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                _context.Categories.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Category created successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while creating category",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // 🔹 Get all categories
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            try
            {
                var list = _context.Categories.ToList();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while fetching categories",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // 🔹 Get category by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var category = _context.Categories.FirstOrDefault(c => c.Id == id);
                if (category == null)
                    return NotFound(new { success = false, message = "Category not found" });

                return Ok(new { success = true, data = category });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while fetching category",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // 🔹 Update category (name & status)
        [HttpPatch("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category model)
        {
            try
            {
                var category = _context.Categories.FirstOrDefault(c => c.Id == id);
                if (category == null)
                    return NotFound(new { success = false, message = "Category not found" });

                if (!string.IsNullOrEmpty(model.CategoryName))
                    category.CategoryName = model.CategoryName;

                if (!string.IsNullOrEmpty(model.Status))
                {
                    if (model.Status != "Active" && model.Status != "InActive")
                        return BadRequest(new { success = false, message = "Status must be Active or InActive" });
                    category.Status = model.Status;
                }

                category.UpdatedAt = DateTime.Now;

                _context.Categories.Update(category);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Category updated successfully",
                    data = category
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while updating category",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // 🔹 Update category status only
        [HttpPatch("update-status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var category = _context.Categories.FirstOrDefault(c => c.Id == id);
                if (category == null)
                    return NotFound(new { success = false, message = "Category not found" });

                if (status != "Active" && status != "InActive")
                    return BadRequest(new { success = false, message = "Status must be Active or InActive" });

                category.Status = status;
                category.UpdatedAt = DateTime.Now;

                _context.Categories.Update(category);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Category status updated successfully",
                    data = category
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while updating category status",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // 🔹 Delete category
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = _context.Categories.FirstOrDefault(c => c.Id == id);
                if (category == null)
                    return NotFound(new { success = false, message = "Category not found" });

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Category deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while deleting category",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}
