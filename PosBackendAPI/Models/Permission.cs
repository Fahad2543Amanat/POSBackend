using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PosBackendAPI.Models
{
    public class Permission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string PermissionName { get; set; }

        [MaxLength(100)]
        public string? PageName { get; set; }

        [JsonIgnore]
        public ICollection<RolePermission>? RolePermissions { get; set; } = new List<RolePermission>();
    }
}