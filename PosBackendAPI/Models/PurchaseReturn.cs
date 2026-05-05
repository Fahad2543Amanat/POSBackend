using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class PurchaseReturn
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PurchaseInvoiceId { get; set; }  // match PurchaseInvoice.Id

        
        public string SupplierName { get; set; }  // fetch from PurchaseInvoice

        [Required]
        public string ProductName { get; set; }   // match PurchaseInvoiceItem.ProductName

        [Required]
        public int ReturnQty { get; set; }

        [Required]
        public decimal ReturnAmount { get; set; }

        public decimal TotalReturnAmount { get; set; }

        public decimal ExtraChargesPercent { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("PurchaseInvoiceId")]
        public PurchaseInvoice? PurchaseInvoice { get; set; }
    }
}