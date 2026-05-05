using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL EXPENSES
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.Expenses
                    .Include(x => x.Category)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    message = "Expenses fetched successfully",
                    data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching expenses",
                    error = ex.Message
                });
            }
        }

        // GET SINGLE EXPENSE
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var expense = await _context.Expenses
                    .Include(x => x.Category)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (expense == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Expense not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = expense
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching expense",
                    error = ex.Message
                });
            }
        }

        // CREATE EXPENSE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Expense model)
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

                if (model.Amount <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Amount must be greater than 0"
                    });
                }

                var category = await _context.ExpenseCategories
                    .FindAsync(model.ExpenseCategoryId);

                if (category == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid Expense Category"
                    });
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                await _context.Expenses.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Expense added successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error creating expense",
                    error = ex.Message
                });
            }
        }

        // UPDATE EXPENSE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Expense model)
        {
            try
            {
                var expense = await _context.Expenses.FindAsync(id);

                if (expense == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Expense not found"
                    });
                }

                var category = await _context.ExpenseCategories
                    .FindAsync(model.ExpenseCategoryId);

                if (category == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid Expense Category"
                    });
                }

                if (model.Amount <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Amount must be greater than 0"
                    });
                }

                expense.Title = model.Title;
                expense.Description = model.Description;
                expense.Amount = model.Amount;
                expense.PaymentMethod = model.PaymentMethod;
                expense.ReferenceNo = model.ReferenceNo;
                expense.ExpenseCategoryId = model.ExpenseCategoryId;
                expense.ExpenseDate = model.ExpenseDate;
                expense.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Expense updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating expense",
                    error = ex.Message
                });
            }
        }

        // DELETE EXPENSE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var expense = await _context.Expenses.FindAsync(id);

                if (expense == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Expense not found"
                    });
                }

                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Expense deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error deleting expense",
                    error = ex.Message
                });
            }
        }
    }
}