//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace PosBackendAPI.Models
//{
//    public class PurchaseStock
//    {
//        [Key]
//        public int Id { get; set; }


//        [StringLength(50)]
//        public string? InvoiceNo { get; set; }

//        // 🔹 Frontend se directly supplier name
//        [Required]
//        [StringLength(150)]
//        public string SupplierName { get; set; } = null!;

//        [Required]
//        [StringLength(100)]
//        public string Barcode { get; set; }

//        [Required]
//        [StringLength(150)]
//        public string ProductName { get; set; }

//        [Required]
//        [Range(1, int.MaxValue)]
//        public int Qty { get; set; }

//        public int Bonus { get; set; }

//        [Range(0.01, double.MaxValue)]
//        public decimal PurchasePrice { get; set; }

//        [Range(0.01, double.MaxValue)]
//        public decimal TotalPurchasePrice { get; set; }

//        [Range(0.01, double.MaxValue)]
//        public decimal SalePrice { get; set; }

//        public decimal DiscountPercent { get; set; }
//        public decimal DiscountPrice { get; set; }

//        [Range(0.01, double.MaxValue)]
//        public decimal NetPrice { get; set; }

//        public decimal ProfitMarginPercent { get; set; }
//        public decimal SalesTaxPercent { get; set; }

//        [Range(0.01, double.MaxValue)]
//        public decimal FinalPrice { get; set; }

//        [Range(0.01, double.MaxValue)]
//        public decimal TotalFinalPrice { get; set; }

//        // 🔹 Invoice level total
//        [Range(0.01, double.MaxValue)]
//        public decimal TotalPurchaseAmount { get; set; }

//        [StringLength(250)]
//        public string? PurchaseRemark { get; set; }

//        public DateTime CreatedAt { get; set; } = DateTime.Now;
//        public DateTime UpdatedAt { get; set; } = DateTime.Now;
//    }
//}
