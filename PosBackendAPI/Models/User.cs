using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public int RoleId { get; set; }

        public Role? Role { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}