using Microsoft.AspNetCore.Mvc;
using SafeVault.Api.Models;
using SafeVault.Api.Helpers;
using System.Text;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SafeVault.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // For demo: In-memory user list
        private static List<User> Users = new List<User>
        {
            new User { UserID = 1, Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("adminpass"), Role = "Admin" },
            new User { UserID = 2, Username = "user", PasswordHash = BCrypt.Net.BCrypt.HashPassword("userpass"), Role = "User" }
        };


        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var username = InputSanitizer.Sanitize(request.Username);
            var user = Users.FirstOrDefault(u => u.Username == username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = GenerateJwtToken(user);
            return Ok(new { token });
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKey12345!SuperSecretKey12345!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var token = new JwtSecurityToken(
                issuer: "SafeVault",
                audience: "SafeVault",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
