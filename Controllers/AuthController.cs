using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IUserService userService,
            IJwtService jwtService,
            ILogger<AuthController> logger = null)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _jwtService = jwtService ?? throw new ArgumentNullException(nameof(jwtService));
            _logger = logger;
        }

        [HttpPost("user/login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            _logger?.LogInformation($"[AUTH CONTROLLER] Processing login attempt for Email: '{loginDto?.Email}'.");

            if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.Email))
            {
                _logger?.LogWarning("[AUTH CONTROLLER] Login attempt failed: Empty or null login DTO payload.");
                return Unauthorized("Invalid email or password");
            }

            var user = await _userService.CheckLogin(loginDto);

            if (user == null)
            {
                _logger?.LogWarning($"[AUTH CONTROLLER] Authentication failed for Email: '{loginDto.Email}'. Invalid credentials or user inactive.");
                return Unauthorized("Invalid email or password");
            }

            var token = await _jwtService.GenerateToken(user);

            _logger?.LogInformation($"[AUTH CONTROLLER] Authentication successful for User ID: '{user.Id}', Email: '{user.Email}', Role: '{user.UserRole}'. JWT Token issued.");

            return Ok(new
            {
                user = new
                {
                    user.Id,
                    user.Prefix,
                    user.Mobile,
                    user.IsActive,
                    user.Email,
                    user.FirstName,
                    user.LastName,
                    user.UserRole
                },
                jwttoken = token
            });
        }
    }
}
