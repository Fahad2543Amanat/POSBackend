//using Microsoft.AspNetCore.Mvc;
//using PosBackendAPI.Data;
//using PosBackendAPI.Models;
//using System.Linq;
//using System.Threading.Tasks;
//using System;

//namespace PosBackendAPI.Controllers
//{
//    [ApiController]
//    [Route("api/purchase-stock")]
//    public class PurchaseStockController : ControllerBase
//    {
//        private readonly AppDbContext _context;

//        public PurchaseStockController(AppDbContext context)
//        {
//            _context = context;
//        }

//        [HttpPost]
//        public async Task<IActionResult> Save([FromBody] PurchaseStock model)
//        {
//            // 🔴 Validation fail
//            if (!ModelState.IsValid)
//            {
//                var errors = ModelState.Values
//                    .SelectMany(v => v.Errors)
//                    .Select(e => e.ErrorMessage)
//                    .ToList();

//                return BadRequest(new
//                {
//                    success = false,
//                    errors
//                });
//            }

//            try
//            {
//                // 🔹 Auto-generate InvoiceNo (MySQL-safe)
//                var lastInvoice = _context.PurchaseStocks
//                                    .OrderByDescending(p => p.Id)
//                                    .Select(p => p.InvoiceNo)
//                                    .FirstOrDefault();

//                int nextNumber = 1;
//                if (!string.IsNullOrEmpty(lastInvoice))
//                {
//                    // Expect format "INV-123", extract number
//                    var parts = lastInvoice.Split('-');
//                    if (parts.Length == 2 && int.TryParse(parts[1], out int lastNum))
//                        nextNumber = lastNum + 1;
//                }

//                model.InvoiceNo = $"INV-{nextNumber}";

//                // 🔹 Set timestamps
//                model.CreatedAt = DateTime.Now;
//                model.UpdatedAt = DateTime.Now;

//                // 🔹 Save PurchaseStock
//                _context.PurchaseStocks.Add(model);

//                // 🔹 Update Product table if exists
//                var product = _context.Products.FirstOrDefault(p => p.Barcode == model.Barcode);
//                if (product != null)
//                {
//                    //// Update quantity including bonus
//                    //product.Quantity += (model.Qty + model.Bonus) * product.PackSize; ;

//                    //// Update purchase & sale prices
//                    //product.PurchasePrice = model.PurchasePrice;
//                    //product.SalePrice = model.SalePrice;

//                    //// Update discount & tax if provided
//                    //if (model.DiscountPercent > 0) product.DiscountPercent = model.DiscountPercent;
//                    //if (model.DiscountPrice > 0) product.DiscountPrice = model.DiscountPrice;
//                    //if (model.SalesTaxPercent > 0) product.TaxPercent = model.SalesTaxPercent;

//                    //// Update timestamp
//                    //product.UpdatedAt = DateTime.Now;

//                    //// Recalculate unit prices & profit margin
//                    //product.CalculateUnitPricesAndProfitMargin();
//                    product.UpdateFromPurchaseStock(model);


//                    _context.Products.Update(product);
//                }

//                await _context.SaveChangesAsync();

//                return Ok(new
//                {
//                    success = true,
//                    message = "Purchase stock saved and updated successfully",
//                    invoiceNo = model.InvoiceNo,
//                    supplierName = model.SupplierName,
//                    data = model
//                });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new
//                {
//                    success = false,
//                    message = "An error occurred while saving purchase stock",
//                    error = ex.Message
//                });
//            }
//        }

//        // 🔹 Get all purchase stocks
//        [HttpGet("all")]
//        public IActionResult GetAll()
//        {
//            var list = _context.PurchaseStocks.ToList();
//            return Ok(new { success = true, total = list.Count, data = list });
//        }

//        // 🔹 Optional: Get purchase stock by ID
//        [HttpGet("{id}")]
//        public IActionResult GetById(int id)
//        {
//            var stock = _context.PurchaseStocks.FirstOrDefault(s => s.Id == id);
//            if (stock == null)
//                return NotFound(new { success = false, message = "Stock not found" });

//            return Ok(new { success = true, data = stock });
//        }

//        // 🔹 Get purchase stocks by InvoiceNo
//        [HttpGet("invoice/{invoiceNo}")]
//        public IActionResult GetByInvoice(string invoiceNo)
//        {
//            var stocks = _context.PurchaseStocks
//                                 .Where(s => s.InvoiceNo == invoiceNo)
//                                 .ToList();

//            if (stocks == null || stocks.Count == 0)
//                return NotFound(new { success = false, message = "No purchase stock found for this invoice" });

//            return Ok(new { success = true, invoiceNo, totalItems = stocks.Count, data = stocks });
//        }
//    }
//}
