using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class PurchaseInvoice
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string? InvoiceNo { get; set; }

        [Required, StringLength(150)]
        public string SupplierName { get; set; } = null!;

        [Range(0.01, double.MaxValue)]
        public decimal TotalPurchaseAmount { get; set; }

        [StringLength(250)]
        public string? PurchaseRemark { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<PurchaseInvoiceItem> Items { get; set; } = new List<PurchaseInvoiceItem>();
    }
}
