using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LedgerCustomerAccountController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LedgerCustomerAccountController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET ALL ACCOUNTS
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accounts = await _context.LedgerCustomerAccounts
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return Ok(accounts);
        }

        // =========================
        // GET BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var account = await _context.LedgerCustomerAccounts.FindAsync(id);

            if (account == null)
                return NotFound(new { message = "Account not found" });

            return Ok(account);
        }

        // =========================
        // CREATE ACCOUNT
        // =========================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LedgerCustomerAccount model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Invalid data" });

                // 🔹 Normalize
                model.AccountName = model.AccountName?.Trim();
                model.EmailAddress = model.EmailAddress?.Trim()?.ToLower();
                model.ContactNumber = model.ContactNumber?.Trim();
                model.Address = model.Address?.Trim();
                model.AccountType = model.AccountType?.Trim();

                // 🔹 VALIDATION
                if (string.IsNullOrWhiteSpace(model.AccountName))
                    return BadRequest(new { message = "AccountName is required" });

                if (string.IsNullOrWhiteSpace(model.AccountType))
                    return BadRequest(new { message = "AccountType is required" });

                // 🔹 DUPLICATE CHECK
                var duplicate = await _context.LedgerCustomerAccounts.AnyAsync(x =>
                    x.AccountName == model.AccountName ||
                    (!string.IsNullOrEmpty(model.EmailAddress) && x.EmailAddress == model.EmailAddress) ||
                    (!string.IsNullOrEmpty(model.ContactNumber) && x.ContactNumber == model.ContactNumber)
                );

                if (duplicate)
                    return Conflict(new { message = "Account already exists" });

                // 🔹 AUTO ACCOUNT CODE
                var lastCode = await _context.LedgerCustomerAccounts
                    .OrderByDescending(x => x.AccountCode)
                    .Select(x => x.AccountCode)
                    .FirstOrDefaultAsync();

                model.AccountCode = lastCode == 0 ? 1001 : lastCode + 1;

                // 🔹 DEFAULTS
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                if (model.OpeningDate == default)
                    model.OpeningDate = DateTime.Now;

                // 🔥 IMPORTANT:
                // OpeningBalance sirf account start value hai
                // LedgerEntry me convert hoga first transaction pe

                _context.LedgerCustomerAccounts.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Account created successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating account",
                    error = ex.Message
                });
            }
        }

        // =========================
        // UPDATE ACCOUNT
        // =========================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LedgerCustomerAccount model)
        {
            try
            {
                var existing = await _context.LedgerCustomerAccounts.FindAsync(id);

                if (existing == null)
                    return NotFound(new { message = "Account not found" });

                // 🔹 Normalize
                model.AccountName = model.AccountName?.Trim();
                model.EmailAddress = model.EmailAddress?.Trim()?.ToLower();
                model.ContactNumber = model.ContactNumber?.Trim();
                model.Address = model.Address?.Trim();
                model.AccountType = model.AccountType?.Trim();

                // 🔹 DUPLICATE CHECK
                var duplicate = await _context.LedgerCustomerAccounts.AnyAsync(x =>
                    x.Id != id &&
                    (
                        x.AccountName == model.AccountName ||
                        (!string.IsNullOrEmpty(model.EmailAddress) && x.EmailAddress == model.EmailAddress) ||
                        (!string.IsNullOrEmpty(model.ContactNumber) && x.ContactNumber == model.ContactNumber)
                    )
                );

                if (duplicate)
                    return Conflict(new { message = "Duplicate account exists" });

                // 🔹 UPDATE FIELDS
                existing.AccountName = model.AccountName;
                existing.EmailAddress = model.EmailAddress;
                existing.ContactNumber = model.ContactNumber;
                existing.Address = model.Address;
                existing.OpeningBalance = model.OpeningBalance;
                existing.OpeningDate = model.OpeningDate;
                existing.AccountType = model.AccountType;
                existing.Status = model.Status;
                existing.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Account updated successfully",
                    data = existing
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error updating account",
                    error = ex.Message
                });
            }
        }

        // =========================
        // DELETE ACCOUNT
        // =========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var account = await _context.LedgerCustomerAccounts.FindAsync(id);

                if (account == null)
                    return NotFound(new { message = "Account not found" });

                _context.LedgerCustomerAccounts.Remove(account);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Account deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error deleting account",
                    error = ex.Message
                });
            }
        }
    }
}