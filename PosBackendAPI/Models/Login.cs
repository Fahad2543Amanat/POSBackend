using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class Login
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}