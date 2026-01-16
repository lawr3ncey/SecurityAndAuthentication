using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SafeVault.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        // Only accessible by users with the Admin role
        [HttpGet("dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Welcome to the Admin Dashboard!" });
        }

        // Example: Only accessible by users with the User role
        [HttpGet("user-section")]
        [Authorize(Roles = "User")]
        public IActionResult GetUserSection()
        {
            return Ok(new { message = "Welcome, User! This is your section." });
        }
    }
}
