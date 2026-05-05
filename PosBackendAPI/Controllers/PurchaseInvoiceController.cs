using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [ApiController]
    [Route("api/purchase-stock")]
    public class PurchaseInvoiceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PurchaseInvoiceController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE PURCHASE
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] PurchaseInvoice model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var strategy = _context.Database.CreateExecutionStrategy();

            try
            {
                await strategy.ExecuteAsync(async () =>
                {
                    using var transaction = await _context.Database.BeginTransactionAsync();

                    try
                    {
                        // 🔹 Generate Invoice No
                        var lastInvoice = await _context.PurchaseInvoices
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.InvoiceNo)
                            .FirstOrDefaultAsync();

                        int next = 1;

                        if (!string.IsNullOrEmpty(lastInvoice))
                        {
                            var parts = lastInvoice.Split('-');
                            if (parts.Length == 2 && int.TryParse(parts[1], out int lastNo))
                                next = lastNo + 1;
                        }

                        model.InvoiceNo = $"INV-{next}";
                        model.CreatedAt = DateTime.Now;
                        model.UpdatedAt = DateTime.Now;

                        await _context.PurchaseInvoices.AddAsync(model);
                        await _context.SaveChangesAsync();

                        // 🔥 UPDATE PRODUCT STOCK USING REAL METHOD
                        foreach (var item in model.Items)
                        {
                            item.PurchaseInvoiceId = model.Id;

                            var product = await _context.Products
                                .FirstOrDefaultAsync(p => p.Barcode == item.Barcode);

                            if (product != null)
                            {
                                // 🔹 NEW CHANGE: multiply Qty by PackSize before saving
                                //int packSize = product.PackSize > 0 ? product.PackSize : 1;
                                //item.Qty = item.Qty * packSize;

                                // Existing logic remains the same
                                product.UpdateFromPurchaseStock(item);
                                _context.Products.Update(product);
                            }
                        }

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                });

                return Ok(new
                {
                    success = true,
                    message = "Purchase invoice saved successfully",
                    invoiceNo = model.InvoiceNo
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // =============================
        // ✅ GET ALL PURCHASE INVOICES
        // =============================
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.PurchaseInvoices
                    .Include(x => x.Items)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching all purchase invoices",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // =============================
        // ✅ GET BY ID
        // =============================
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var invoice = await _context.PurchaseInvoices
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (invoice == null)
                    return NotFound(new { success = false, message = "Invoice not found" });

                return Ok(new { success = true, data = invoice });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error fetching invoice with ID {id}",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // =============================
        // ✅ GET BY INVOICE NO
        // =============================
        [HttpGet("invoice/{invoiceNo}")]
        public async Task<IActionResult> GetByInvoice(string invoiceNo)
        {
            try
            {
                var invoice = await _context.PurchaseInvoices
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(x => x.InvoiceNo == invoiceNo);

                if (invoice == null)
                    return NotFound(new { success = false, message = "Invoice not found" });

                return Ok(new { success = true, data = invoice });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error fetching invoice with InvoiceNo {invoiceNo}",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // =============================
        // ✅ DELETE INVOICE
        // =============================
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var invoice = await _context.PurchaseInvoices
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (invoice == null)
                    return NotFound(new { success = false, message = "Invoice not found" });

                _context.PurchaseInvoices.Remove(invoice);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error deleting invoice with ID {id}",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}