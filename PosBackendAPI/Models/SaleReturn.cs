using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class SaleReturn
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SaleId { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public int ReturnQty { get; set; }

        [Required]
        public decimal RefundAmount { get; set; }

        public decimal TotalRefundAmount { get; set; }

        public decimal ExtraDiscountPercent { get; set; } = 0;

        // ✅ NEW FIELD (IMPORTANT)
        public decimal ProfitLoss { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("SaleId")]
        public Sale? Sale { get; set; }
    }
}