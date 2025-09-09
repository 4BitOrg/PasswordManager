using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordMangerApi.Data;
using PasswordMangerApi.Models;
using PasswordMangerApi.Services;

namespace PasswordMangerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context) { _context = context; }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] string password)
        {
            var user = await _context.MasterUsers.FirstOrDefaultAsync();
            if (user == null) return Unauthorized("No master user set.");

            bool valid = CryptoService.VerifyPassword(password, user.MasterPasswordHash, user.Salt);
            if (!valid) return Unauthorized("Wrong password");

            // Optionally return JWT Token here
            return Ok("Login success");
        }

        [HttpPost("setup")]
        public async Task<IActionResult> SetupMaster([FromBody] string password)
        {
            if (await _context.MasterUsers.AnyAsync())
                return BadRequest("Master password already set.");

            var (hash, salt) = CryptoService.HashPassword(password);
            var master = new MasterUser { MasterPasswordHash = hash, Salt = salt };
            _context.MasterUsers.Add(master);
            await _context.SaveChangesAsync();
            return Ok("Master password set");
        }
    }
}
