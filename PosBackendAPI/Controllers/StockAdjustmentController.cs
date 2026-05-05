using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockAdjustmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StockAdjustmentController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL (Grid ke liye)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.StockAdjustments
                .Include(x => x.Product)
                .OrderByDescending(x => x.Date)
                .Select(x => new
                {
                    x.Id,
                    ProductName = x.Product.ProductName,
                    x.Product.Store,
                    x.Product.Warehouse,
                    x.StockOnHand,
                    x.AdjustmentQty,
                    x.Person,
                    x.Date
                })
                .ToListAsync();

            return Ok(data);
        }

        // ✅ GET BY ID (single record view)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.StockAdjustments
                .Include(x => x.Product)
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    ProductName = x.Product.ProductName,
                    x.StockOnHand,
                    x.AdjustmentQty,
                    x.Person,
                    x.Date
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // ✅ POST → STOCK ADJUST
        [HttpPost]
        public async Task<IActionResult> AdjustStock([FromBody] List<StockAdjustment> models)
        {
            if (models == null || !models.Any())
                return BadRequest("No stock adjustment data provided");

            var strategy = _context.Database.CreateExecutionStrategy();

            IActionResult response = null;

            try
            {
                await strategy.ExecuteAsync(async () =>
                {
                    using var transaction = await _context.Database.BeginTransactionAsync();

                    try
                    {
                        var results = new List<object>();

                        foreach (var model in models)
                        {
                            var product = await _context.Products
                                .FirstOrDefaultAsync(x => x.Id == model.ProductId);

                            if (product == null)
                            {
                                response = NotFound($"Product not found (ID: {model.ProductId})");
                                return;
                            }

                            model.StockOnHand = product.Quantity;

                            int newQuantity = product.Quantity + model.AdjustmentQty;

                            if (newQuantity < 0)
                            {
                                response = BadRequest($"Insufficient stock for Product ID: {model.ProductId}");
                                return;
                            }

                            product.Quantity = newQuantity;

                            model.Date = DateTime.Now;

                            await _context.StockAdjustments.AddAsync(model);

                            results.Add(new
                            {
                                productId = model.ProductId,
                                oldStock = model.StockOnHand,
                                adjustment = model.AdjustmentQty,
                                updatedStock = product.Quantity
                            });
                        }

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        response = Ok(new
                        {
                            message = "Stock adjusted successfully",
                            data = results
                        });
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                });

                return response!;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while adjusting stock",
                    error = ex.Message
                });
            }
        }
    }
}
