using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentReminderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentReminderController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ 1. Create Reminder
        [HttpPost]
        public async Task<IActionResult> CreateReminder(PaymentReminder reminder)
        {
            reminder.CreatedAt = DateTime.Now;
            reminder.Status = ReminderStatus.Pending;

            _context.PaymentReminders.Add(reminder);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Reminder created successfully",
                reminder
            });
        }

        // 📅 2. Get All Reminders (optional filter later)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.PaymentReminders
                .Include(x => x.Account)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(data);
        }

        // 🔔 3. Get Due Reminders (IMPORTANT for alerts)
        [HttpGet("due")]
        public async Task<IActionResult> GetDueReminders()
        {
            var now = DateTime.Now;

            var due = await _context.PaymentReminders
                .Include(x => x.Account)
                .Where(x =>
                    x.Status == ReminderStatus.Pending &&
                    x.DueDateTime <= now &&
                    !x.IsDeleted)
                .ToListAsync();

            return Ok(due);
        }

        // ✅ 4. Mark as Completed
        [HttpPut("complete/{id}")]
        public async Task<IActionResult> MarkCompleted(int id)
        {
            var reminder = await _context.PaymentReminders.FindAsync(id);

            if (reminder == null)
                return NotFound();

            reminder.Status = ReminderStatus.Completed;
            reminder.CompletedAt = DateTime.Now;
            reminder.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Reminder marked as completed"
            });
        }

        // ❌ 5. Delete Reminder (soft delete recommended)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reminder = await _context.PaymentReminders.FindAsync(id);

            if (reminder == null)
                return NotFound();

            reminder.IsDeleted = true;
            reminder.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Reminder deleted successfully"
            });
        }
    }
}