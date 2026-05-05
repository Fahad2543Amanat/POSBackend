using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL ATTENDANCE
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.Attendances
                    .OrderByDescending(x => x.AttendanceDate)
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // CREATE ATTENDANCE (CHECK IN)
        [HttpPost("check-in")]
        public async Task<IActionResult> CheckIn([FromBody] Attendance model)
        {
            try
            {
                var exists = await _context.Attendances
                    .AnyAsync(x => x.EmployeeId == model.EmployeeId
                    && x.AttendanceDate.Date == model.AttendanceDate.Date);

                if (exists)
                    return BadRequest("Attendance already exists for this date");

                var attendance = new Attendance
                {
                    EmployeeId = model.EmployeeId,
                    EmployeeName = model.EmployeeName,
                    AttendanceDate = model.AttendanceDate.Date,
                    CheckIn = model.CheckIn,
                    Location = model.Location,
                    Status = model.Status,
                    Note = model.Note,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                await _context.Attendances.AddAsync(attendance);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Check-in saved successfully",
                    data = new
                    {
                        id = attendance.Id,
                        employeeId = attendance.EmployeeId,
                        employeeName = attendance.EmployeeName,
                        attendanceDate = attendance.AttendanceDate.ToString("yyyy-MM-dd"),
                        checkIn = attendance.CheckIn.ToString("HH:mm"),
                        checkOut = attendance.CheckOut?.ToString("HH:mm"),
                        workingHours = attendance.WorkingHours.ToString("0.00"),
                        location = attendance.Location,
                        status = attendance.Status,
                        note = attendance.Note
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // CHECK OUT (POST JSON body style)
        public class CheckOutModel
        {
            public int EmployeeId { get; set; }
            public DateTime CheckOut { get; set; }
        }

        [HttpPost("check-out")]
        public async Task<IActionResult> CheckOut([FromBody] CheckOutModel model)
        {
            try
            {
                // 🔹 Step 1: Find latest open attendance (CheckOut null)
                var attendance = await _context.Attendances
                    .Where(x => x.EmployeeId == model.EmployeeId && x.CheckOut == null)
                    .OrderByDescending(x => x.AttendanceDate)
                    .FirstOrDefaultAsync();

                if (attendance == null)
                    return BadRequest("No active check-in found for this employee");

                // 🔹 Step 2: Prevent invalid checkout (checkout before checkin)
                if (model.CheckOut < attendance.CheckIn)
                    return BadRequest("Check-out time cannot be before check-in time");

                // 🔹 Step 3: Assign checkout
                attendance.CheckOut = model.CheckOut;

                // 🔹 Step 4: Calculate working hours
                var working = attendance.CheckOut.Value - attendance.CheckIn;
                attendance.WorkingHours = (decimal)working.TotalHours;

                // 🔹 Step 5: Auto update status (optional)
                if (attendance.WorkingHours < 4)
                    attendance.Status = "Half Day";
                else if (attendance.WorkingHours >= 8)
                    attendance.Status = "Full Day";

                attendance.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Check-out successful",
                    data = new
                    {
                        id = attendance.Id,
                        employeeId = attendance.EmployeeId,
                        employeeName = attendance.EmployeeName,
                        attendanceDate = attendance.AttendanceDate.ToString("yyyy-MM-dd"),
                        checkIn = attendance.CheckIn.ToString("yyyy-MM-dd HH:mm"),
                        checkOut = attendance.CheckOut?.ToString("yyyy-MM-dd HH:mm"),
                        workingHours = attendance.WorkingHours.ToString("0.00"),
                        location = attendance.Location,
                        status = attendance.Status,
                        note = attendance.Note
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET EMPLOYEE ATTENDANCE
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetEmployeeAttendance(int employeeId)
        {
            try
            {
                var data = await _context.Attendances
                    .Where(x => x.EmployeeId == employeeId)
                    .OrderByDescending(x => x.AttendanceDate)
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}