using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SafeVault.API.Controllers
{
    [ApiController]
    [Route("api/vault")]
    public class VaultController : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("audit")]
        public IActionResult GetAuditLogs()
        {
            return Ok(new
            {
                message = "Sensitive audit logs - Admin only"
            });
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok(new
            {
                message = "User profile data"
            });
        }
    }
}