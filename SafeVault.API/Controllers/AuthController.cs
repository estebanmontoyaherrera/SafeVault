using Microsoft.AspNetCore.Mvc;
using SafeVault.API.Services;
using SafeVault.API.Security;
using SafeVault.API.DTOs;

namespace SafeVault.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly TokenService _tokenService;

        public AuthController(AuthService authService, TokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRequest request)
        {
            if (!InputValidator.IsValidEmail(request.Email))
                return BadRequest("Invalid email");

            if (InputValidator.ContainsSqlInjection(request.Email))
                return BadRequest("Malicious input");

            var user = await _authService.Register(request.Email, request.Password);

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            var user = await _authService.Login(request.Email, request.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _tokenService.GenerateToken(user);

            return Ok(new { token });
        }
    }
}