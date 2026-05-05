using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class SaleItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // 🔹 FK
        [Required]
        public int SaleId { get; set; }

        [ForeignKey("SaleId")]
        public Sale? Sale { get; set; }

        // 🔹 Product identification
        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = null!;

        // 🔹 POS columns
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Qty { get; set; }

        public decimal DiscountPercent { get; set; } = 0;

        // 🔹 Row total → backend calculate karega
        public decimal SubTotal { get; set; }

        // 🔹 Profit columns
        public decimal ProfitAmount { get; set; } = 0;
        public decimal ProfitPercent { get; set; } = 0;

        /// <summary>
        /// Calculate profit for this sale item based on product's UnitPurchasePrice
        /// </summary>
        /// <param name="unitPurchasePrice">Unit purchase price of product</param>
        public void CalculateProfit(decimal unitPurchasePrice)
        {
            // ✅ Discounted price per unit
            var discountedPrice = Price * (1 - DiscountPercent / 100m);

            // ✅ Profit amount for total qty
            ProfitAmount = Math.Round((discountedPrice - unitPurchasePrice) * Qty, 2);

            // ✅ Profit percent based on SubTotal (more accurate for reports)
            SubTotal = Math.Round(discountedPrice * Qty, 2);

            ProfitPercent = SubTotal > 0
                ? Math.Round((ProfitAmount / SubTotal) * 100, 2)
                : 0;
        }
    }
}
