using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

[ApiController]
[Route("api/unit")]
public class UnitController : ControllerBase
{
    private readonly AppDbContext _context;

    public UnitController(AppDbContext context)
    {
        _context = context;
    }

    // ===============================
    // 🔹 CREATE UNIT
    // ===============================
    [HttpPost]
    public async Task<IActionResult> Create(Unit model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var exists = await _context.Units.AnyAsync(x =>
            x.UnitName == model.UnitName || x.ShortName == model.ShortName);

        if (exists)
            return BadRequest(new { success = false, message = "Unit already exists" });

        _context.Units.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Unit created", data = model });
    }

    // ===============================
    // 🔹 GET ALL
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.Units
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return Ok(new { success = true, data });
    }

    // ===============================
    // 🔹 GET BY ID
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var unit = await _context.Units.FindAsync(id);

        if (unit == null)
            return NotFound(new { success = false, message = "Unit not found" });

        return Ok(new { success = true, data = unit });
    }

    // ===============================
    // 🔹 UPDATE
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Unit model)
    {
        var unit = await _context.Units.FindAsync(id);

        if (unit == null)
            return NotFound(new { success = false, message = "Unit not found" });

        var duplicate = await _context.Units.AnyAsync(x =>
            (x.UnitName == model.UnitName || x.ShortName == model.ShortName)
            && x.Id != id);

        if (duplicate)
            return BadRequest(new { success = false, message = "Unit already exists" });

        unit.UnitName = model.UnitName;
        unit.ShortName = model.ShortName;

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Unit updated" });
    }

    // ===============================
    // 🔹 DELETE
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var unit = await _context.Units.FindAsync(id);

        if (unit == null)
            return NotFound(new { success = false, message = "Unit not found" });

        _context.Units.Remove(unit);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Unit deleted" });
    }
}
