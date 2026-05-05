using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public enum ReminderStatus
    {
        Pending = 0,
        Completed = 1
    }

    public class PaymentReminder
    {
        public int Id { get; set; }

        // 🔹 FK → Customer Account
        [Required]
        public int AccountId { get; set; }

        public LedgerCustomerAccount? Account { get; set; }

        // 🔥 Combined Date + Time (Reminder trigger point)
        [Required]
        public DateTime DueDateTime { get; set; }

        // 💰 Optional promised/expected amount
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Amount { get; set; }

        // 📝 Optional note (e.g. "customer will pay next week")
        [MaxLength(250)]
        public string Note { get; set; }

        // 🔔 Reminder status
        public ReminderStatus Status { get; set; } = ReminderStatus.Pending;

        // 🔕 Prevent duplicate alerts
        public bool IsNotified { get; set; } = false;

        // ✅ FIX ADD THIS
        public bool IsDeleted { get; set; } = false;

        // 🧑 Optional (future multi-user support)
        public int? CreatedBy { get; set; }

        // 🕒 Tracking fields
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ✅ When payment is done or reminder closed
        public DateTime? CompletedAt { get; set; }
    }
}