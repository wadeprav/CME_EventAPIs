using CME.Interface;
using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("user/login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            var user = await _userService.CheckLogin(loginDto);

            if (user == null)
                return Unauthorized("Invalid email or password");

            var token = await _jwtService.GenerateToken(user);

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
