using System;
using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class Store
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string StoreName { get; set; } = string.Empty;

        [Required]
        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
