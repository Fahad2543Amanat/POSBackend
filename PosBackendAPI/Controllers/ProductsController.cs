using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosBackendAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // ================================
        // ✅ GENERATE UNIQUE SKU
        // ================================
        [HttpGet("generate-sku")]
        public async Task<IActionResult> GenerateSku()
        {
            try
            {
                string sku;
                bool exists = true;

                while (exists)
                {
                    sku = "SKU-" + new Random().Next(10000000, 99999999);

                    exists = await _context.Products.AnyAsync(p => p.SKU == sku);

                    if (!exists)
                        return Ok(new { sku });
                }

                return StatusCode(500, new { message = "SKU generation failed" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error generating SKU",
                    error = ex.Message
                });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProduct product)
        {
            try
            {
                // 🔴 Required field validations
                if (product == null)
                    return BadRequest(new { message = "Product data is required." });

                if (string.IsNullOrWhiteSpace(product.ProductName))
                    return BadRequest(new { message = "Product name is required." });

                if (string.IsNullOrWhiteSpace(product.Category))
                    return BadRequest(new { message = "Category is required." });

                if (string.IsNullOrWhiteSpace(product.Location))
                    return BadRequest(new { message = "Location is required." });

                if (product.PurchasePrice <= 0)
                    return BadRequest(new { message = "Purchase price must be greater than zero." });

                if (product.SalePrice <= 0)
                    return BadRequest(new { message = "Sale price must be greater than zero." });

                if (product.Quantity < 0)
                    return BadRequest(new { message = "Quantity cannot be negative." });

                //if (product.QuantityAlert < 0)
                //    return BadRequest(new { message = "Quantity alert cannot be negative." });

                if (string.IsNullOrWhiteSpace(product.Unit))
                    return BadRequest(new { message = "Unit is required." });

                if (product.PackSize <= 0)
                    return BadRequest(new { message = "Pack size must be greater than zero." });

                // 🔹 Trim inputs (avoid whitespace duplicates)
                product.ProductName = product.ProductName?.Trim();
                product.Barcode = product.Barcode?.Trim();

                // 🟢 SET DEFAULT VALUE → "Gen Item"
                product.Store = string.IsNullOrWhiteSpace(product.Store) ? "Gen Store" : product.Store.Trim();
                product.Warehouse = string.IsNullOrWhiteSpace(product.Warehouse) ? "Gen Warehouse" : product.Warehouse.Trim();
                product.SellingType = string.IsNullOrWhiteSpace(product.SellingType) ? "Gen Category" : product.SellingType.Trim();
                product.SubCategory = string.IsNullOrWhiteSpace(product.SubCategory) ? "Gen Sub-Category" : product.SubCategory.Trim();
                product.Brand = string.IsNullOrWhiteSpace(product.Brand) ? "Gen Brand" : product.Brand.Trim();
                product.Unit = string.IsNullOrWhiteSpace(product.Unit) ? "Gen Unit" : product.Unit.Trim();
                product.Manufacturer = string.IsNullOrWhiteSpace(product.Manufacturer) ? "Gen Manufacturer" : product.Manufacturer.Trim();
                product.Warranty = string.IsNullOrWhiteSpace(product.Warranty) ? "2 year" : product.Warranty.Trim();

                
                // ✅ DUPLICATE CHECK (Product Name OR Barcode)
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p =>
                        p.ProductName.ToLower() == product.ProductName.ToLower()
                        || (!string.IsNullOrEmpty(product.Barcode) && p.Barcode == product.Barcode));

                if (existingProduct != null)
                {
                    if (existingProduct.ProductName.ToLower() == product.ProductName.ToLower())
                        return BadRequest(new { message = "Product with same name already exists." });

                    if (!string.IsNullOrEmpty(product.Barcode) && existingProduct.Barcode == product.Barcode)
                        return BadRequest(new { message = "Product with same barcode already exists." });
                }

                // ================================
                // ✅ SKU DUPLICATE CHECK
                // ================================
                if (!string.IsNullOrEmpty(product.SKU))
                {
                    var skuExists = await _context.Products.AnyAsync(p => p.SKU == product.SKU);

                    if (skuExists)
                        return BadRequest(new { message = "SKU already exists." });
                }

                // ================================
                // 🔹 HANDLE IMAGE UPLOAD
                // ================================
                if (product.ImageFile != null)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }

                    // Save relative path in DB
                    product.ProductImage = "/images/" + fileName;
                }

                // 🔹 Calculate unit prices & profit margin per item
                product.CalculateUnitPricesAndProfitMargin();

               

                // 🔹 Save to DB
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product created successfully",
                    productId = product.Id,
                    unitPurchasePrice = product.UnitPurchasePrice,
                    unitSalePrice = product.UnitSalePrice,
                    profitMarginPercent = product.ProfitMarginPercent,
                    totalStockUnits = product.Quantity,
                    minStockLevel = product.MinStockLevel,
                    productImage = product.ProductImage
                });
            }
            catch (Exception ex)
            {
                // 🔹 Show detailed inner exception from MySQL if any
                return StatusCode(500, new
                {
                    message = "An error occurred while creating product",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // 🔹 Get all products
        [HttpGet("all")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _context.Products.ToListAsync();

                return Ok(new
                {
                    message = "All products fetched successfully",
                    total = products.Count,
                    data = products
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching products",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // ================================
        // 🔹 LOW STOCK PRODUCTS
        // ================================
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockProducts()
        {
            try
            {
                var data = await _context.Products
                    .Where(p => p.Quantity <= p.MinStockLevel)
                    .Select(p => new
                    {
                        p.Id,
                        p.ProductName,
                        p.Quantity,
                        p.MinStockLevel,
                        p.SKU,
                        p.Category,
                        p.Brand
                    })
                    .ToListAsync();

                return Ok(new
                {
                    message = "Low stock products fetched successfully",
                    total = data.Count,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching low stock products",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // 🔹 Update product by Id
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] CreateProduct updatedProduct)
        {
            try
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
                if (product == null)
                    return NotFound(new { message = "Product not found" });

                // 🔹 Update fields (keep validations same as create)
                if (!string.IsNullOrWhiteSpace(updatedProduct.ProductName))
                    product.ProductName = updatedProduct.ProductName.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Category))
                    product.Category = updatedProduct.Category.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.SubCategory))
                    product.SubCategory = updatedProduct.SubCategory.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Brand))
                    product.Brand = updatedProduct.Brand.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Location))
                    product.Location = updatedProduct.Location.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Store))
                    product.Store = updatedProduct.Store.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Warehouse))
                    product.Warehouse = updatedProduct.Warehouse.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Unit))
                    product.Unit = updatedProduct.Unit.Trim();

                // 🔹 Update numeric fields if > 0
                if (updatedProduct.PurchasePrice > 0)
                    product.PurchasePrice = updatedProduct.PurchasePrice;

                if (updatedProduct.SalePrice > 0)
                    product.SalePrice = updatedProduct.SalePrice;

                if (updatedProduct.PackSize > 0)
                    product.PackSize = updatedProduct.PackSize;

                if (updatedProduct.Quantity >= 0)
                    product.Quantity = updatedProduct.Quantity;

                if (updatedProduct.MinStockLevel >= 0)
                    product.MinStockLevel = updatedProduct.MinStockLevel;

                if (!string.IsNullOrWhiteSpace(updatedProduct.Barcode))
                    product.Barcode = updatedProduct.Barcode.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Description))
                    product.Description = updatedProduct.Description.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Warranty))
                    product.Warranty = updatedProduct.Warranty.Trim();

                if (!string.IsNullOrWhiteSpace(updatedProduct.Manufacturer))
                    product.Manufacturer = updatedProduct.Manufacturer.Trim();

                if (updatedProduct.ManufacturerDate.HasValue)
                    product.ManufacturerDate = updatedProduct.ManufacturerDate;

                if (updatedProduct.ExpiryDate.HasValue)
                    product.ExpiryDate = updatedProduct.ExpiryDate;

                if (!string.IsNullOrWhiteSpace(updatedProduct.ProductImage))
                    product.ProductImage = updatedProduct.ProductImage;

                // 🔹 Recalculate unit prices & profit margin
                product.CalculateUnitPricesAndProfitMargin();

                product.UpdatedAt = DateTime.Now;

                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product updated successfully",
                    productId = product.Id,
                    unitPurchasePrice = product.UnitPurchasePrice,
                    unitSalePrice = product.UnitSalePrice,
                    profitMarginPercent = product.ProfitMarginPercent,
                    totalStockUnits = product.Quantity,

                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating product",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // 🔹 Delete product by Id
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                {
                    return NotFound(new
                    {
                        message = "Product not found"
                    });
                }

                // 🔴 STOCK CHECK
                if (product.Quantity > 0)
                {
                    return BadRequest(new
                    {
                        message = "Product cannot be deleted because stock is greater than 0",
                        currentStock = product.Quantity
                    });
                }

                // ✅ TRY DELETE
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product deleted successfully"
                });
            }
            catch (DbUpdateException ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;

                string tableName = "another table";

                try
                {
                   
                    var match = System.Text.RegularExpressions.Regex.Match(
                        errorMessage,
                        @"\.`([^`]+)`"
                    );

                    if (match.Success)
                    {
                        tableName = match.Groups[1].Value;
                    }
                }
                catch
                {
                    tableName = "another table";
                }

                
                return BadRequest(new
                {
                    message = $"This product cannot be deleted because it is already used in {tableName}."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting product",
                    error = ex.Message
                });
            }
        }

    }
}
