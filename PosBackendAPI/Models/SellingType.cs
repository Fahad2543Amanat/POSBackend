using System;
using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class SellingType
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string SellingTypeName { get; set; } = string.Empty;

        [Required]
        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
