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
    [Route("api/subcategory")]
    public class SubCategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubCategoryController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SubCategory model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == model.CategoryId);

            var inputName = model.SubCategoryName.Trim();

            if (!categoryExists)
                return BadRequest(new { success = false, message = "Invalid Category" });

            var duplicate = await _context.SubCategories
                .AnyAsync(x => x.SubCategoryName.Trim() == inputName &&
                               x.CategoryId == model.CategoryId);

            if (duplicate)
                return BadRequest(new { success = false, message = "Sub Category already exists in this category" });
            model.SubCategoryName = inputName;
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;

            await _context.SubCategories.AddAsync(model);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Sub Category created", data = model });
        }

        // ✅ GET ALL
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.SubCategories
                .AsNoTracking()
                .Include(x => x.Category)
                .Select(x => new
                {
                    x.Id,
                    x.SubCategoryName,
                    x.Description,
                    x.Status,
                    CategoryId = x.CategoryId,
                    CategoryName = x.Category != null ? x.Category.CategoryName : ""
                })
                .ToListAsync();

            return Ok(new { success = true, data = list });
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubCategory model)
        {
            var subCategory = await _context.SubCategories
                .FirstOrDefaultAsync(x => x.Id == id);

            var inputName = model.SubCategoryName.Trim();

            if (subCategory == null)
                return NotFound(new { success = false, message = "Not found" });

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == model.CategoryId);

            if (!categoryExists)
                return BadRequest(new { success = false, message = "Invalid Category" });

            var duplicate = await _context.SubCategories
                .AnyAsync(x => x.Id != id &&
                               x.SubCategoryName.Trim() == inputName &&
                               x.CategoryId == model.CategoryId);

            if (duplicate)
                return BadRequest(new { success = false, message = "Duplicate Sub Category" });

            subCategory.SubCategoryName = model.SubCategoryName;
            subCategory.CategoryId = model.CategoryId;
            subCategory.Description = model.Description;
            subCategory.Status = model.Status;
            subCategory.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Updated successfully" });
        }

        // ✅ DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var subCategory = await _context.SubCategories
                .FirstOrDefaultAsync(x => x.Id == id);

            if (subCategory == null)
                return NotFound(new { success = false, message = "Not found" });

            _context.SubCategories.Remove(subCategory);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Deleted successfully" });
        }

        // ✅ STATUS UPDATE
        [HttpPatch("status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id)
        {
            var subCategory = await _context.SubCategories
                .FirstOrDefaultAsync(x => x.Id == id);

            if (subCategory == null)
                return NotFound(new { success = false, message = "Not found" });

            subCategory.Status = !subCategory.Status;
            subCategory.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Status updated",
                status = subCategory.Status
            });
        }
    }
}
