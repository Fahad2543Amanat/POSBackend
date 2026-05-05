using System.ComponentModel.DataAnnotations;

namespace PosBackendAPI.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(150)]
        public string EmployeeName { get; set; }

        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public decimal WorkingHours { get; set; } = 0;

        [MaxLength(100)]
        public string? Location { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; }

        [MaxLength(250)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}