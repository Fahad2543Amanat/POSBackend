using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class AttendanceRequest
    {
        [Required]
        public int EmployeeId { get; set; }

        public string? Location { get; set; }

        public string? Status { get; set; }

        public string? Note { get; set; }
    }
}