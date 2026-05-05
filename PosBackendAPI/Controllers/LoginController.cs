using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;
using PosBackendAPI.Models;

namespace PosBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Hard-coded Super Admin credentials
        private const string SuperAdminUsername = "marwanoptical";
        private const string SuperAdminPassword = "marwanoptical123";

        // All pages in the system
        private readonly List<string> AllPages = new()
        {
            "Attendance.jsx", "Customers.jsx", "Employees.jsx", "Suppliers.jsx",
            "ExpiredProducts.jsx", "LowStocks.jsx", "PurchaseStock.jsx", "StockAdjustment.jsx",
            "Brands.jsx", "Category.jsx", "SubCategory.jsx", "ExpenseCategory.jsx",
            "Expenses.jsx", "PurchaseHistory.jsx", "SalesHistory.jsx", "POS.jsx",
            "CreateProduct.jsx", "ViewProducts.jsx", "SaleReport.jsx", "PurchaseReport.jsx",
            "PurchaseReturn.jsx", "SaleReturn.jsx", "Roles.jsx", "User.jsx",
            "SellingType.jsx", "Store.jsx", "Warehouse.jsx", "Units.jsx",
            "Dashboard.jsx", "SuperAdmin.jsx"
        };

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Login
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] Login model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Username and Password are required" });

                // -----------------------
                // 1️⃣ Super Admin Login
                // -----------------------
                if (model.Username.Equals(SuperAdminUsername, StringComparison.OrdinalIgnoreCase) &&
                    model.Password == SuperAdminPassword)
                {
                    return Ok(new
                    {
                        message = "Super Admin login successful",
                        user = new
                        {
                            Id = 0,
                            FullName = "Super Admin",
                            Username = SuperAdminUsername,
                            Email = "superadmin@example.com",
                            Status = "Active",
                            Role = new
                            {
                                Id = 0,
                                RoleName = "Super Admin",
                                // Super Admin gets ALL pages
                                Permissions = AllPages.Select((p, idx) => new
                                {
                                    Id = idx + 1,
                                    PermissionName = p.Replace(".jsx", ""),
                                    PageName = p
                                }).ToList()
                            }
                        }
                    });
                }

                // -----------------------
                // 2️⃣ Normal/Admin User Login
                // -----------------------
                var user = await _context.Users
                    .Include(u => u.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.Username.ToLower() == model.Username.ToLower());

                if (user == null)
                    return Unauthorized(new { message = "Invalid username or password" });

                // Check password
                if (user.Password != model.Password)
                    return Unauthorized(new { message = "Invalid username or password" });

                // Remove password from response
                user.Password = null;

                // Get user's permissions (hide SuperAdmin.jsx for Admin/normal users)
                var permissions = user.Role?.RolePermissions?
                    .Where(rp => rp.Permission.PageName != "SuperAdmin.jsx")
                    .Select(rp => new
                    {
                        rp.Permission.Id,
                        rp.Permission.PermissionName,
                        rp.Permission.PageName
                    }).ToList();

                return Ok(new
                {
                    message = "Login successful",
                    user = new
                    {
                        user.Id,
                        user.FullName,
                        user.Username,
                        user.Email,
                        user.Status,
                        Role = new
                        {
                            user.Role.Id,
                            user.Role.RoleName,
                            Permissions = permissions
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}