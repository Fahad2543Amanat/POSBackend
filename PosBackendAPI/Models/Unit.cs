using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class Unit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Unit name is required")]
        [StringLength(100)]
        public string UnitName { get; set; } = null!;

        [Required(ErrorMessage = "Short name is required")]
        [StringLength(20)]
        public string ShortName { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
