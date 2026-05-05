using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseReturnController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PurchaseReturnController(AppDbContext context)
        {
            _context = context;
        }

        // 🔍 GET PURCHASE BY INVOICE ID
        [HttpGet("invoice/{purchaseId}")]
        public async Task<IActionResult> GetPurchaseById(int purchaseId)
        {
            var purchase = await _context.PurchaseInvoices
                                         .Include(p => p.Items)
                                         .FirstOrDefaultAsync(p => p.Id == purchaseId);

            if (purchase == null)
                return NotFound("Purchase invoice not found");

            return Ok(purchase);
        }

        // 💾 CREATE PURCHASE RETURN
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseReturn([FromBody] List<PurchaseReturn> models)
        {
            if (models == null || !models.Any())
                return BadRequest("No purchase return data provided.");

            try
            {
                decimal totalReturn = 0; // 🔹 Track total return amount
                var results = new List<object>();

                foreach (var model in models)
                {
                    if (model.ReturnQty <= 0)
                        return BadRequest($"Return qty must be greater than 0 for {model.ProductName}");

                    // 🔹 Fetch purchase invoice with items
                    var purchase = await _context.PurchaseInvoices
                                                 .Include(p => p.Items)
                                                 .FirstOrDefaultAsync(p => p.Id == model.PurchaseInvoiceId);

                    if (purchase == null)
                        return BadRequest($"Purchase invoice {model.PurchaseInvoiceId} not found");

                    model.SupplierName = purchase.SupplierName;

                    var item = purchase.Items.FirstOrDefault(i => i.ProductName == model.ProductName);
                    if (item == null)
                        return BadRequest($"{model.ProductName} not found in this purchase");

                    // 🔹 Get product for stock validation
                    var product = await _context.Products
                                                .FirstOrDefaultAsync(p => p.ProductName == model.ProductName);
                    if (product == null)
                        return BadRequest($"{model.ProductName} not found in products");

                    // 🔹 Already returned units
                    var alreadyReturnedQty = await _context.PurchaseReturns
                        .Where(x => x.PurchaseInvoiceId == model.PurchaseInvoiceId &&
                                    x.ProductName == model.ProductName)
                        .SumAsync(x => (int?)x.ReturnQty) ?? 0;

                    // 🔹 Remaining purchasable units
                    var remainingUnits = item.Qty - alreadyReturnedQty; // <-- use item.Qty directly (total units)

                    // 🔴 Validation 1: Cannot return more than purchased units
                    if (remainingUnits <= 0)
                        return BadRequest($"{model.ProductName} already fully returned");

                    if (model.ReturnQty > remainingUnits)
                        return BadRequest($"Only {remainingUnits} units can be returned for {model.ProductName}");

                    // 🔴 Validation 2: Cannot return more than current stock
                    if (model.ReturnQty > product.Quantity)
                        return BadRequest(
                            $"Stock insufficient! Only {product.Quantity} units available for return of {model.ProductName}"
                        );

                    // 💰 Calculate return amount based on units
                    var perUnitPrice = item.TotalFinalPrice / item.Qty; // <-- FIX: divide by total units
                    var returnAmount = perUnitPrice * model.ReturnQty;

                    // 🔹 Apply extra charges if any
                    if (model.ExtraChargesPercent > 0)
                    {
                        var extraCharge = returnAmount * model.ExtraChargesPercent / 100;
                        returnAmount -= extraCharge;
                    }

                    model.ReturnAmount = returnAmount;
                    totalReturn += returnAmount;

                    // 📦 Update product stock (unit-based)
                    product.Quantity -= model.ReturnQty;

                    results.Add(new
                    {
                        model.ProductName,
                        model.ReturnQty,
                        model.ReturnAmount,
                        RemainingStock = product.Quantity
                    });
                }

                // 🔹 Save all purchase returns
                foreach (var model in models)
                {
                    model.TotalReturnAmount = totalReturn;
                    await _context.PurchaseReturns.AddAsync(model);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Purchase return successful",
                    TotalReturnAmount = totalReturn,
                    details = results
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, stack = ex.StackTrace });
            }
        }

        // 📄 GET ALL PURCHASE RETURNS (history)
        [HttpGet]
        public async Task<IActionResult> GetAllReturns()
        {
            var data = await _context.PurchaseReturns
                                     .Include(x => x.PurchaseInvoice)
                                     .OrderByDescending(x => x.Id)
                                     .ToListAsync();

            var history = data.Select(x => new
            {
                x.Id,
                x.PurchaseInvoiceId,
                x.SupplierName,
                x.ProductName,
                x.ReturnQty,
                x.ExtraChargesPercent,
                x.ReturnAmount,
                x.TotalReturnAmount,
                x.CreatedAt,
                InvoiceNo = x.PurchaseInvoice != null ? x.PurchaseInvoice.InvoiceNo : null
            });

            return Ok(history);
        }
    }
}