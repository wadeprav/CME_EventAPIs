using CME.Model;
using CME.Services;
using CME.Services.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CME.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _userRepository;
        private readonly AuthService _authService;
        private readonly JwtService _jwtService;

        public AuthController(UserRepository userRepository, AuthService authService, JwtService jwtService)
        {
            _userRepository = userRepository;
            _authService = authService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult RegisterUser(User user)
        {
            _userRepository.RegisterUser(user);
            return Ok(new { responsecode = "201", message = "User registered successfully." });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            if (_authService.AuthenticateUser(user.UserId, user.Password))
            {
                var token = _jwtService.GenerateToken(user.UserId);
                return Ok(new { responsecode = "200", message = "success", token });
            }

            return Unauthorized("Authentication failed.");
        }
    }
}

