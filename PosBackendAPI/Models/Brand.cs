using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class Brand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Brand name is required")]
        [StringLength(150)]
        public string BrandName { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
