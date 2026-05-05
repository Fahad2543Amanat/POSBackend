using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExpenseCategoryId { get; set; }

        [Required(ErrorMessage = "Expense title is required")]
        [StringLength(150)]
        public string Title { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        public string? PaymentMethod { get; set; }

        public string? ReferenceNo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [ForeignKey("ExpenseCategoryId")]
        public ExpenseCategory? Category { get; set; }
    }
}