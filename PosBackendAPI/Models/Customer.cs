using System;
using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string CustomerName { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        [Required]
        [MaxLength(10)]
        public string Status { get; set; }   // Active / InActive

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
