using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public enum AccountStatus
    {
        Active = 0,
        Inactive = 1
    }

    public class LedgerCustomerAccount
    {
        public int Id { get; set; }

        // 🔹 Unique auto-generated account code
        [Required]
        public int AccountCode { get; set; }

        [Required]
        [MaxLength(150)]
        public string AccountName { get; set; }

        [MaxLength(150)]
        [EmailAddress]
        public string EmailAddress { get; set; }

        [MaxLength(20)]
        public string ContactNumber { get; set; }

        // 🔥 OPENING BALANCE (STARTING POINT OF LEDGER)
        // 👉 This is ONLY initial balance, not running balance
        [Column(TypeName = "decimal(18,2)")]
        public decimal OpeningBalance { get; set; }

        public DateTime OpeningDate { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        // 🔥 ACCOUNT TYPE (Customer/Supplier/Dealer etc.)
        [MaxLength(50)]
        public string AccountType { get; set; }

        public AccountStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}