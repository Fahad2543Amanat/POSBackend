using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseCategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpenseCategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL CATEGORIES
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.ExpenseCategories
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    message = "Categories fetched successfully",
                    data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching categories",
                    error = ex.Message
                });
            }
        }

        // GET CATEGORY BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var category = await _context.ExpenseCategories.FindAsync(id);

                if (category == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Category not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = category
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching category",
                    error = ex.Message
                });
            }
        }

        // CREATE CATEGORY
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExpenseCategory model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid data",
                        errors = ModelState
                    });
                }

                if (string.IsNullOrWhiteSpace(model.CategoryName))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Category name is required"
                    });
                }

                var exists = await _context.ExpenseCategories
                    .AnyAsync(x => x.CategoryName.ToLower() == model.CategoryName.ToLower());

                if (exists)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Category already exists"
                    });
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                await _context.ExpenseCategories.AddAsync(model);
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
                    message = "Error creating category",
                    error = ex.Message
                });
            }
        }

        // UPDATE CATEGORY
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseCategory model)
        {
            try
            {
                var category = await _context.ExpenseCategories.FindAsync(id);

                if (category == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Category not found"
                    });
                }

                if (string.IsNullOrWhiteSpace(model.CategoryName))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Category name is required"
                    });
                }

                var exists = await _context.ExpenseCategories
                    .AnyAsync(x => x.CategoryName.ToLower() == model.CategoryName.ToLower() && x.Id != id);

                if (exists)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Category name already exists"
                    });
                }

                category.CategoryName = model.CategoryName;
                category.Description = model.Description;
                category.IsActive = model.IsActive;
                category.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Category updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating category",
                    error = ex.Message
                });
            }
        }

        // DELETE CATEGORY
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = await _context.ExpenseCategories.FindAsync(id);

                if (category == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Category not found"
                    });
                }

                var used = await _context.Expenses
                    .AnyAsync(x => x.ExpenseCategoryId == id);

                if (used)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Category cannot be deleted because it is used in expenses"
                    });
                }

                _context.ExpenseCategories.Remove(category);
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
                    message = "Error deleting category",
                    error = ex.Message
                });
            }
        }
    }
}