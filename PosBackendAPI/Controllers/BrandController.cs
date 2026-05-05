using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

[ApiController]
[Route("api/brand")]
public class BrandController : ControllerBase
{
    private readonly AppDbContext _context;

    public BrandController(AppDbContext context)
    {
        _context = context;
    }

    // ===============================
    // 🔹 CREATE BRAND
    // ===============================
    [HttpPost]
    public async Task<IActionResult> Create(Brand model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var exists = await _context.Brands
            .AnyAsync(x => x.BrandName == model.BrandName);

        if (exists)
            return BadRequest(new { success = false, message = "Brand already exists" });

        _context.Brands.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = "Brand created successfully",
            data = model
        });
    }

    // ===============================
    // 🔹 GET ALL BRANDS
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.Brands
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return Ok(new { success = true, data });
    }

    // ===============================
    // 🔹 GET BRAND BY ID
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _context.Brands.FindAsync(id);

        if (brand == null)
            return NotFound(new { success = false, message = "Brand not found" });

        return Ok(new { success = true, data = brand });
    }

    // ===============================
    // 🔹 UPDATE BRAND
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Brand model)
    {
        var brand = await _context.Brands.FindAsync(id);

        if (brand == null)
            return NotFound(new { success = false, message = "Brand not found" });

        var duplicate = await _context.Brands
            .AnyAsync(x => x.BrandName == model.BrandName && x.Id != id);

        if (duplicate)
            return BadRequest(new { success = false, message = "Brand already exists" });

        brand.BrandName = model.BrandName;

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Brand updated successfully" });
    }

    // ===============================
    // 🔹 DELETE BRAND
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _context.Brands.FindAsync(id);

        if (brand == null)
            return NotFound(new { success = false, message = "Brand not found" });

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Brand deleted successfully" });
    }
}
