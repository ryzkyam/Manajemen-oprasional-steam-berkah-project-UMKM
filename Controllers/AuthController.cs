using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WebApplicationSteamMotor.Data;
using WebApplicationSteamMotor.Models;

namespace WebApplicationSteamMotor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // ===========================
        // 🔹 REGISTER
        // ===========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return BadRequest("Username dan password wajib diisi.");

            // Cek username unik
            bool userExists = await _context.Users.AnyAsync(u => u.Username == user.Username);
            if (userExists)
                return BadRequest("Username sudah terdaftar!");

            // Hash password
            user.Password = HashPassword(user.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registrasi berhasil!", user.Username });
        }

        // ===========================
        // 🔹 LOGIN
        // ===========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.Username) || string.IsNullOrWhiteSpace(login.Password))
                return BadRequest("Username dan password wajib diisi.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == login.Username);
            if (user == null)
                return Unauthorized("Username tidak ditemukan!");

            if (!VerifyPassword(login.Password, user.Password))
                return Unauthorized("Password salah!");

            return Ok(new
            {
                message = "Login berhasil!",
                username = user.Username,
                role = user.Role
            });
        }

        // ===========================
        // 🔹 Password Helper Methods
        // ===========================
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            return HashPassword(inputPassword) == storedHash;
        }
    }
}
