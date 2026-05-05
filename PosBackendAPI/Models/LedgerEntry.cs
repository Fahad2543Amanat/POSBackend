using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PosBackendAPI.Models
{
    public class LedgerEntry
    {
        public int Id { get; set; }

        // 🔹 FK → LedgerCustomerAccount
        public int AccountId { get; set; }

        public DateTime Date { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Debit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        // 🔥 RUNNING BALANCE (AUTO CALCULATED)
        // 👉 NEVER SEND FROM FRONTEND
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        public DateTime CreatedAt { get; set; }

        // 🔥 NAVIGATION PROPERTY
        public LedgerCustomerAccount? Account { get; set; }
    }
}