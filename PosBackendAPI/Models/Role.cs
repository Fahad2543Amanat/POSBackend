using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PosBackendAPI.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string RoleName { get; set; }

        [JsonIgnore]
        public ICollection<User>? Users { get; set; } = new List<User>();

        public ICollection<RolePermission>? RolePermissions { get; set; } = new List<RolePermission>();

        public DateTime CreatedAt { get; set; }
    }
}