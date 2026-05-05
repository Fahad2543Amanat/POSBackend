using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LedgerEntryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LedgerEntryController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // 🔥 ADD LEDGER ENTRY (CORE LOGIC)
        // =========================
        [HttpPost]
        public async Task<IActionResult> AddEntry([FromBody] LedgerEntry model)
        {
            try
            {
                // 🔹 STEP 1: Validate Account
                var account = await _context.LedgerCustomerAccounts
                    .FirstOrDefaultAsync(x => x.Id == model.AccountId);

                if (account == null)
                    return NotFound(new { message = "Account not found" });

                // 🔹 STEP 2: Get last ledger entry balance
                var lastBalance = await _context.LedgerEntries
                    .Where(x => x.AccountId == model.AccountId)
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.Balance)
                    .FirstOrDefaultAsync();

                // 🔥 STEP 3: Decide starting balance
                // If no ledger entry exists → use OpeningBalance
                decimal previousBalance = lastBalance == 0
                    ? account.OpeningBalance
                    : lastBalance;

                // 🔥 STEP 4: CORE CALCULATION
                decimal newBalance = previousBalance + model.Debit - model.Credit;

                // 🔹 STEP 5: System controlled values
                model.Balance = newBalance;
                model.Date = DateTime.Now;
                model.CreatedAt = DateTime.Now;

                // ❌ prevent navigation loop
                model.Account = null;

                // 🔹 STEP 6: Save
                _context.LedgerEntries.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Ledger entry added successfully",
                    accountId = model.AccountId,
                    previousBalance,
                    debit = model.Debit,
                    credit = model.Credit,
                    newBalance
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error adding ledger entry",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔹 GET LEDGER BY ACCOUNT
        // =========================
        [HttpGet("{accountId}")]
        public async Task<IActionResult> GetLedger(int accountId)
        {
            var account = await _context.LedgerCustomerAccounts
                .FirstOrDefaultAsync(x => x.Id == accountId);

            if (account == null)
                return NotFound(new { message = "Account not found" });

            var entries = await _context.LedgerEntries
                .Where(x => x.AccountId == accountId)
                .OrderBy(x => x.Id)
                .ToListAsync();

            decimal runningBalance = account.OpeningBalance;

            var result = entries.Select(x =>
            {
                decimal previousBalance = runningBalance;

                runningBalance = runningBalance + x.Debit - x.Credit;

                return new
                {
                    x.Id,
                    x.AccountId,
                    x.Date,
                    x.Description,
                    x.Debit,
                    x.Credit,

                    // 🔥 NEW ADDITIONS
                    PreviousBalance = previousBalance,
                    NewBalance = runningBalance
                };
            }).ToList();

            return Ok(new
            {
                accountId = accountId,
                openingBalance = account.OpeningBalance,
                ledger = result,
                closingBalance = runningBalance
            });
        }
    }
}