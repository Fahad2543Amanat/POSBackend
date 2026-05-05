using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleReturnController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SaleReturnController(AppDbContext context)
        {
            _context = context;
        }

        // 🔍 GET SALE BY INVOICE
        [HttpGet("invoice/{invoiceNo}")]
        public async Task<IActionResult> GetSaleByInvoice(string invoiceNo)
        {
            var sale = await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.InvoiceNo == invoiceNo);

            if (sale == null)
                return NotFound("Invoice not found");

            return Ok(sale);
        }

        // 💾 CREATE SALE RETURN (MULTIPLE ITEMS)
        [HttpPost]
        public async Task<IActionResult> CreateSaleReturn([FromBody] List<SaleReturn> models)
        {
            if (models == null || !models.Any())
                return BadRequest("No sale return data provided.");

            try
            {
                decimal totalRefund = 0;
                var results = new List<object>();

                foreach (var model in models)
                {
                    if (model.ReturnQty <= 0)
                        return BadRequest($"Return qty must be greater than 0 for {model.ProductName}");

                    var saleItem = await _context.SaleItems
                        .FirstOrDefaultAsync(x =>
                            x.SaleId == model.SaleId &&
                            x.ProductName == model.ProductName);

                    if (saleItem == null)
                        return BadRequest($"{model.ProductName} not found in this sale");

                    var alreadyReturnedQty = await _context.SaleReturns
                        .Where(x => x.SaleId == model.SaleId &&
                                    x.ProductName == model.ProductName)
                        .SumAsync(x => (int?)x.ReturnQty) ?? 0;

                    var remainingQty = saleItem.Qty - alreadyReturnedQty;

                    if (remainingQty <= 0)
                        return BadRequest($"{model.ProductName} already fully returned");

                    if (model.ReturnQty > remainingQty)
                        return BadRequest($"Only {remainingQty} qty can be returned for {model.ProductName}");

                    // 💰 Calculate refund
                    var perItemPrice = saleItem.SubTotal / saleItem.Qty;
                    var refund = perItemPrice * model.ReturnQty;

                    // 💸 Profit Reverse Calculation
                    var perItemProfit = saleItem.ProfitAmount / saleItem.Qty;
                    var profitLoss = perItemProfit * model.ReturnQty;

                    if (model.ExtraDiscountPercent > 0)
                    {
                        var extraDiscountAmount = refund * model.ExtraDiscountPercent / 100;
                        refund -= extraDiscountAmount;
                    }

                    model.RefundAmount = Math.Round(refund, 2);
                    model.ProfitLoss = Math.Round(profitLoss, 2);

                    totalRefund += refund;

                    // 📦 Update product stock
                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.ProductName == model.ProductName);

                    if (product != null)
                        product.Quantity += model.ReturnQty;

                    results.Add(new
                    {
                        model.ProductName,
                        model.ReturnQty,
                        model.RefundAmount,
                        model.ProfitLoss
                    });
                }

                // Set total refund in each returned item
                foreach (var model in models)
                {
                    model.TotalRefundAmount = totalRefund;
                    await _context.SaleReturns.AddAsync(model);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Sale return successful",
                    TotalRefundAmount = totalRefund,
                    details = results
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, stack = ex.StackTrace });
            }
        }

        // 📄 GET ALL SALE RETURNS (history)
        [HttpGet]
        public async Task<IActionResult> GetAllReturns()
        {
            var data = await _context.SaleReturns
                .Include(x => x.Sale)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var history = data.Select(x => new
            {
                x.Id,
                x.SaleId,
                x.ProductName,
                x.ReturnQty,
                x.ExtraDiscountPercent,
                x.RefundAmount,
                x.ProfitLoss,
                x.TotalRefundAmount,
                x.CreatedAt,
                InvoiceNo = x.Sale != null ? x.Sale.InvoiceNo : null
            });

            return Ok(history);
        }
    }
}