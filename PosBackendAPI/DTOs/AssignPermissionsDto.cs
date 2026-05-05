using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.DTOs
{
    public class AssignPermissionsDto
    {
        [Required]
        public int RoleId { get; set; }

        [Required]
        public List<int> PermissionIds { get; set; }
    }
}