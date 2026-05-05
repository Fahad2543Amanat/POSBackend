using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using PosBackendAPI.Models; // Make sure aap DTO is folder me bana lo
using BCrypt.Net;

namespace PosBackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("signup")]
        public IActionResult Signup([FromBody] UserSignupDto model)
        {
            var connStr = _config.GetConnectionString("DefaultConnection");

            try
            {
                using var conn = new MySqlConnection(connStr);
                conn.Open();

                // Check if email already exists
                var checkCmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM users WHERE email=@Email", conn);
                checkCmd.Parameters.AddWithValue("@Email", model.Email);
                var exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (exists > 0)
                    return BadRequest("Email already exists");

                // Hash the password
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

                // Insert new user
                var cmd = new MySqlCommand(
                    "INSERT INTO users (name,email,password) VALUES (@Name,@Email,@Password)", conn);
                cmd.Parameters.AddWithValue("@Name", model.Name);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);

                cmd.ExecuteNonQuery();

                return Ok("Signup successful");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
