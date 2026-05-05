using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class Sale
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [StringLength(50)]
        public string? InvoiceNo { get; set; }

        // 🔹 POS → Walk In Customer default
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = "Walk In Customer";

        [Required]
        public DateTime SaleDate { get; set; } = DateTime.Now;

        // 🔹 Items total
        public decimal SubTotal { get; set; }

        // 🔹 Order level discounts
        public decimal DiscountPercent { get; set; } = 0;

        public decimal FlatDiscount { get; set; } = 0;

        // 🔹 Misc (Round off / service etc)
        public decimal MiscAmount { get; set; } = 0;

        // 🔹 Calculated → % + flat
        public decimal TotalDiscount { get; set; }

        // 🔹 Final payable
        public decimal GrandTotal { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔹 Navigation
        public List<SaleItem> Items { get; set; } = new();

        // 🔹 Logged-in user's Full Name (for tracking who made the sale)
        [Required]
        [StringLength(100)]
        public string UserFullName { get; set; } = string.Empty;
    }
}
