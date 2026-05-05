using Microsoft.AspNetCore.Mvc;
using PosBackendAPI.Data;
using PosBackendAPI.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/sale")]
public class SaleController : ControllerBase
{
    private readonly AppDbContext _context;

    public SaleController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] Sale model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (model.Items == null || model.Items.Count == 0)
            return BadRequest("Sale must have at least one item");

        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 🔹 Auto-generate invoice
                var lastInvoice = await _context.Sales
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.InvoiceNo)
                    .FirstOrDefaultAsync();

                int next = 1;
                if (!string.IsNullOrEmpty(lastInvoice))
                {
                    var parts = lastInvoice.Split('-');
                    if (parts.Length > 1 && int.TryParse(parts[1], out int num))
                        next = num + 1;
                }

                model.InvoiceNo = $"ORD-{next}";
                model.CreatedAt = DateTime.Now;
                model.SaleDate = DateTime.Now;

                decimal grandTotal = 0;

                // 🔹 STOCK VALIDATION, UPDATE & PROFIT CALCULATION
                foreach (var item in model.Items)
                {
                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.ProductName == item.ProductName);

                    if (product == null)
                        return BadRequest($"Product not found: {item.ProductName}");

                    if (product.Quantity < item.Qty)
                        return BadRequest($"Insufficient stock: {item.ProductName}");

                    // ✅ Deduct stock
                    product.Quantity -= item.Qty;

                    // ✅ Discounted price per unit
                    var discountedUnitPrice = item.Price * (1 - item.DiscountPercent / 100m);

                    // ✅ Row subtotal
                    item.SubTotal = Math.Round(discountedUnitPrice * item.Qty, 2);

                    // ✅ Profit calculations
                    item.ProfitAmount = Math.Round(
                        (discountedUnitPrice - product.UnitPurchasePrice) * item.Qty, 2);

                    item.ProfitPercent = item.SubTotal > 0
                        ? Math.Round((item.ProfitAmount / item.SubTotal) * 100, 2)
                        : 0;

                    grandTotal += item.SubTotal;
                }

                // 🔹 Set totals in sale
                model.SubTotal = grandTotal;

                model.TotalDiscount = model.DiscountPercent > 0
                    ? Math.Round(grandTotal * model.DiscountPercent / 100, 2) + model.FlatDiscount
                    : model.FlatDiscount;

                model.GrandTotal = Math.Round(
                    grandTotal - model.TotalDiscount + model.MiscAmount, 2);

                // 🔹 Save logged-in user's full name
                // Assumes frontend sends model.UserFullName
                if (string.IsNullOrEmpty(model.UserFullName))
                    model.UserFullName = "Unknown User";

                // 🔹 SAVE SALE
                _context.Sales.Add(model);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Sale saved successfully",
                    invoice = model.InvoiceNo,
                    grandTotal = model.GrandTotal,
                    user = model.UserFullName,
                    items = model.Items.Select(i => new
                    {
                        i.ProductName,
                        i.Qty,
                        i.Price,
                        i.DiscountPercent,
                        i.SubTotal,
                        i.ProfitAmount,
                        i.ProfitPercent
                    })
                });
            }
            catch (DbUpdateException dbEx)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "Database error while saving the sale",
                    error = dbEx.InnerException?.Message ?? dbEx.Message
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred",
                    error = ex.Message
                });
            }
        });
    }

    // ===============================
    // 🔹 GET ALL SALES
    // ===============================
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _context.Sales
            .Include(s => s.Items)
            .OrderByDescending(s => s.Id)
            .ToListAsync();

        var salesData = sales.Select(s => new
        {
            s.Id,
            s.InvoiceNo,
            s.CustomerName,
            s.SaleDate,
            SubTotal = s.Items.Sum(i => i.SubTotal),
            TotalDiscount = (s.Items.Sum(i => i.SubTotal) * s.DiscountPercent / 100) + s.FlatDiscount,
            GrandTotal = (s.Items.Sum(i => i.SubTotal) -
                         ((s.Items.Sum(i => i.SubTotal) * s.DiscountPercent / 100) + s.FlatDiscount))
                         + s.MiscAmount,
            Items = s.Items.Select(i => new
            {
                i.Id,
                i.ProductName,
                i.Price,
                i.Qty,
                i.DiscountPercent,
                i.SubTotal
            })
        });

        return Ok(new
        {
            success = true,
            total = sales.Count,
            data = salesData
        });
    }

    // ===============================
    // 🔹 GET SALE BY ID
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null)
            return NotFound(new { success = false, message = "Sale not found" });

        var saleData = new
        {
            sale.Id,
            sale.InvoiceNo,
            sale.CustomerName,
            sale.SaleDate,
            SubTotal = sale.Items.Sum(i => i.SubTotal),
            TotalDiscount = (sale.Items.Sum(i => i.SubTotal) * sale.DiscountPercent / 100) + sale.FlatDiscount,
            GrandTotal = (sale.Items.Sum(i => i.SubTotal) -
                         ((sale.Items.Sum(i => i.SubTotal) * sale.DiscountPercent / 100) + sale.FlatDiscount))
                         + sale.MiscAmount,
            Items = sale.Items.Select(i => new
            {
                i.Id,
                i.ProductName,
                i.Price,
                i.Qty,
                i.DiscountPercent,
                i.SubTotal
            })
        };

        return Ok(new { success = true, data = saleData });
    }

    // ===============================
    // 🔹 GET SALE BY INVOICE
    // ===============================
    [HttpGet("invoice/{invoiceNo}")]
    public async Task<IActionResult> GetByInvoice(string invoiceNo)
    {
        var sale = await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.InvoiceNo.Trim() == invoiceNo.Trim());

        if (sale == null)
            return NotFound(new { success = false, message = "Sale not found" });

        var saleData = new
        {
            sale.Id,
            sale.InvoiceNo,
            sale.CustomerName,
            sale.SaleDate,
            SubTotal = sale.Items.Sum(i => i.SubTotal),
            TotalDiscount = (sale.Items.Sum(i => i.SubTotal) * sale.DiscountPercent / 100) + sale.FlatDiscount,
            GrandTotal = (sale.Items.Sum(i => i.SubTotal) -
                         ((sale.Items.Sum(i => i.SubTotal) * sale.DiscountPercent / 100) + sale.FlatDiscount))
                         + sale.MiscAmount,
            Items = sale.Items.Select(i => new
            {
                i.Id,
                i.ProductName,
                i.Price,
                i.Qty,
                i.DiscountPercent,
                i.SubTotal
            })
        };

        return Ok(new { success = true, data = saleData });
    }

    // ===============================
    // 🔹 TOP SELLING PRODUCTS
    // ===============================
    [HttpGet("top-selling")]
    public async Task<IActionResult> GetTopSelling(
        string filter = "all",
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        try
        {
            var query = _context.Sales
                .Include(s => s.Items)
                .AsQueryable();

            // 🔹 Apply Filters
            if (filter == "today")
            {
                var today = DateTime.Today;
                query = query.Where(s => s.SaleDate.Date == today);
            }
            else if (filter == "weekly")
            {
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                query = query.Where(s => s.SaleDate >= startOfWeek);
            }
            else if (filter == "monthly")
            {
                var now = DateTime.Now;
                query = query.Where(s => s.SaleDate.Month == now.Month && s.SaleDate.Year == now.Year);
            }
            else if (filter == "custom")
            {
                if (!startDate.HasValue || !endDate.HasValue)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "StartDate and EndDate are required for custom filter"
                    });
                }

                query = query.Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate);
            }

            // 🔹 Top Selling Logic
            var topProducts = await query
                .SelectMany(s => s.Items)
                .GroupBy(i => i.ProductName)
                .Select(g => new
                {
                    productName = g.Key,
                    totalSold = g.Sum(x => x.Qty),
                    totalRevenue = g.Sum(x => x.SubTotal)
                })
                .OrderByDescending(x => x.totalSold)
                .Take(10)
                .ToListAsync();

            return Ok(new
            {
                success = true,
                count = topProducts.Count,
                data = topProducts
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Error while fetching top selling products",
                error = ex.Message // SQA ke liye visible, production me hide kar sakte ho
            });
        }
    }
}