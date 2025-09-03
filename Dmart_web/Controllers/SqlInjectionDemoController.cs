
using Dmart_web.Core.Models;
using Dmart_web.Data.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Dmart_web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SqlInjectionDemoController : ControllerBase
    {
        private readonly SqlInjectionDemoContext _context;

        public SqlInjectionDemoController(SqlInjectionDemoContext context)
        {
            _context = context;
        }
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        //[HttpPost("register")]
        //public async Task<IActionResult> Register([FromBody] UserDemo user)
        //{
        //    if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
        //        return BadRequest("Username and Password are required");

        //    _context.UserDemo.Add(user);
        //    await _context.SaveChangesAsync();

        //    return Ok("User registered successfully");
        //}

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDemo user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return BadRequest("Username and Password are required");

            user.Password = HashPassword(user.Password); 

            _context.UserDemo.Add(user);
            await _context.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        [HttpGet("vulnerable-login")]
        public IActionResult VulnerableLogin(string username, string password)
        {
            string query = $"SELECT * FROM UserDemo WHERE Username = '{username}' AND Password = '{password}'";

            var user = _context.UserDemo.FromSqlRaw(query).FirstOrDefault();

            if (user != null)
                return Ok("Login successful (vulnerable)");

            return Unauthorized("Invalid username or password");
        }

        [HttpPost("safe-login")]
        public IActionResult SafeLogin([FromBody] UserDemo loginRequest)
        {
            string hashedPassword = HashPassword(loginRequest.Password);

            var user = _context.UserDemo
                .FirstOrDefault(u => u.Username == loginRequest.Username && u.Password == hashedPassword);

            if (user != null)
                return Ok("Login successful (safe)");

            return Unauthorized("Invalid username or password");
        }

    }
}
