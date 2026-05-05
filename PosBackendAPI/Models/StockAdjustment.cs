using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class StockAdjustment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public CreateProduct? Product { get; set; }

        
        public int StockOnHand { get; set; }   // current system qty

        [Required]
        public int AdjustmentQty { get; set; } // + ya -

        

        public DateTime Date { get; set; } = DateTime.Now;

        public string Person { get; set; }
    }
}
