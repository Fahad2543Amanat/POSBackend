using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class CreateProduct
    {
        public int Id { get; set; }

        public string Store { get; set; }
        public string Warehouse { get; set; }

        public string ProductName { get; set; }
        public string SKU { get; set; }

        public string SellingType { get; set; }

        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Brand { get; set; }

        public string Unit { get; set; }
        public string Location { get; set; }
        public int PackSize { get; set; }

        public string Barcode { get; set; }
        public string Description { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }

        // Unit prices after dividing by pack size
        public decimal UnitPurchasePrice { get; set; } = 0;
        public decimal UnitSalePrice { get; set; } = 0;

        // Profit margin as percentage
        public decimal ProfitMarginPercent { get; set; }

        // Tax percentage (0 if none)
        public decimal TaxPercent { get; set; } = 0;

        // Default discount (optional)
        public decimal DiscountPercent { get; set; } = 0;
        public decimal DiscountPrice { get; set; } = 0;

        // Current quantity in stock
        public int Quantity { get; set; }

        // Minimum stock level for low stock alert
        public int MinStockLevel { get; set; } = 0;
        public string Warranty { get; set; }
        public string Manufacturer { get; set; }
        public DateTime? ManufacturerDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string? ProductImage { get; set; }

        // 🔹 New property to accept uploaded file from frontend
        // 👇 ADD THIS
        [NotMapped]
        public IFormFile ImageFile { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Net Sale Price after Tax
        /// </summary>
        public decimal NetSalePrice => UnitSalePrice - (UnitSalePrice * TaxPercent / 100);

        /// <summary>
        /// Calculate Unit Prices and Profit Margin %
        /// </summary>
        public void CalculateUnitPricesAndProfitMargin()
        {
            if (PackSize > 0)
            {
               // UnitPurchasePrice = Math.Round(PurchasePrice / PackSize, 2);
                UnitSalePrice = Math.Round(SalePrice / PackSize, 2);
            }

            if (UnitSalePrice > 0 && UnitPurchasePrice > 0)
            {
                // ProfitMarginPercent = Math.Round((NetSalePrice - UnitPurchasePrice) / NetSalePrice * 100, 2);
                ProfitMarginPercent = Math.Round((UnitSalePrice - UnitPurchasePrice) / UnitSalePrice * 100, 2);
            }
        }

        /// <summary>
        /// Update product quantity and prices after a purchase stock
        /// </summary>
        //public void UpdateFromPurchaseStock(PurchaseInvoiceItem stock)
        //{
        //    if (PackSize <= 0) return;

        //    // 📦 New stock
        //    var purchasedUnits = stock.Qty * PackSize;   // paid units
        //    var bonusUnits = stock.Bonus * PackSize;     // free units
        //    var totalNewUnits = purchasedUnits + bonusUnits;

        //    if (totalNewUnits <= 0) return;

        //    // 💰 Cost only for purchased units (bonus free)
        //    var newPurchaseUnitCost = stock.PurchasePrice / PackSize;
        //    var newTotalCost = purchasedUnits * newPurchaseUnitCost;

        //    // 🔢 Update UnitPurchasePrice based on this new batch including bonus
        //    UnitPurchasePrice = Math.Round(newTotalCost / totalNewUnits, 2);

        //    // 📦 Update Quantity
        //    Quantity += totalNewUnits;

        //    // 🏷 Update pack prices
        //    PurchasePrice = stock.PurchasePrice;
        //    SalePrice = stock.SalePrice;

        //    // 🧾 Recalculate unit sale price per pack
        //    UnitSalePrice = Math.Round(SalePrice / PackSize, 2);

        //    // 🎯 Optional tax/discount update
        //    if (stock.DiscountPercent > 0)
        //        DiscountPercent = stock.DiscountPercent;

        //    if (stock.SalesTaxPercent > 0)
        //        TaxPercent = stock.SalesTaxPercent;

        //    UpdatedAt = DateTime.Now;

        //    // 📊 Recalculate profit margin based on updated unit prices
        //    if (UnitSalePrice > 0 && UnitPurchasePrice > 0)
        //    {
        //        ProfitMarginPercent = Math.Round(
        //            (NetSalePrice - UnitPurchasePrice) / NetSalePrice * 100,
        //            2
        //        );
        //    }
        //}

        public void UpdateFromPurchaseStock(PurchaseInvoiceItem stock)
        {
            if (PackSize <= 0) return;

            // 📦 Convert packs to units
            var purchasedUnits = stock.Qty * PackSize;   // paid units
            var bonusUnits = stock.Bonus * PackSize;     // free units
            var totalNewUnits = purchasedUnits + bonusUnits;

            if (totalNewUnits <= 0) return;

            // 🔹 Step 1: Start with raw purchase price per pack
            decimal purchasePricePerPack = stock.PurchasePrice;

            // 🔹 Step 2: Apply purchase tax (tax affects cost price)
            if (stock.SalesTaxPercent > 0)
            {
                purchasePricePerPack += purchasePricePerPack * stock.SalesTaxPercent / 100;
            }

            // 🔹 Step 3: Apply purchase discount AFTER tax
            if (stock.DiscountPercent > 0)
            {
                purchasePricePerPack -= purchasePricePerPack * stock.DiscountPercent / 100;
            }

            // 🔹 Step 4: Convert pack price to unit purchase price
            // Reason: DB column UnitPurchasePrice must store single unit cost
            decimal purchaseUnitPrice = purchasePricePerPack / PackSize;

            // 🔹 Step 5: Calculate total cost only for paid units
            // Bonus units add stock but do not add cost
            decimal totalCost = purchaseUnitPrice * purchasedUnits;

            // 🔹 Step 6: Average cost across total units (including bonus)
            // This prevents inflated cost when bonus stock exists
            UnitPurchasePrice = Math.Round(totalCost / totalNewUnits, 2);

            // 📦 Update stock quantity
            Quantity += totalNewUnits;

            // 🏷 Keep original purchase price (pack level reference)
            PurchasePrice = stock.PurchasePrice;

            // ❗ Sale price remains untouched as per requirement
            // So we DO NOT overwrite SalePrice from purchase invoice

            // 🔹 Update tax and discount tracking fields
            TaxPercent = stock.SalesTaxPercent;
            DiscountPercent = stock.DiscountPercent;

            // 🧾 Recalculate unit sale price from pack sale price
            UnitSalePrice = Math.Round(SalePrice / PackSize, 2);

            UpdatedAt = DateTime.Now;

            // 📊 Recalculate profit margin based on updated purchase cost
            if (UnitSalePrice > 0 && UnitPurchasePrice > 0)
            {
                ProfitMarginPercent = Math.Round(
                    (UnitSalePrice - UnitPurchasePrice) / UnitSalePrice * 100,
                    2
                );
            }
        }
    }
}
