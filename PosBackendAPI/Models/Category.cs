using System;
using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string CategoryName { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

}
