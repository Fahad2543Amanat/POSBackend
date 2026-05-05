using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace PosBackendAPI.Models
{
    public class PurchaseInvoiceItem
    {
        [Key]
        public int Id { get; set; }

        public int PurchaseInvoiceId { get; set; }

        [JsonIgnore]
        public PurchaseInvoice? PurchaseInvoice { get; set; }

        [Required, StringLength(100)]
        public string Barcode { get; set; }

        [Required, StringLength(150)]
        public string ProductName { get; set; }

        [Range(1, int.MaxValue)]
        public int Qty { get; set; }

        public int Bonus { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal TotalPurchasePrice { get; set; }
        public decimal SalePrice { get; set; }

        public decimal DiscountPercent { get; set; }
        public decimal DiscountPrice { get; set; }

        public decimal NetPrice { get; set; }
        public decimal ProfitMarginPercent { get; set; }
        public decimal SalesTaxPercent { get; set; }

        public decimal FinalPrice { get; set; }
        public decimal TotalFinalPrice { get; set; }
    }
}
