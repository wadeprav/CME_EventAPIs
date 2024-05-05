using CME.Interface;
using CME.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userRepository;
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;

        public AuthController(IConfiguration configuration, IUserService userRepository)
        {
            _userRepository = userRepository;

            _secretKey = configuration["JwtSettings:SecretKey"];
            _issuer = configuration["JwtSettings:Issuer"];
            _audience = configuration["JwtSettings:Audience"];
        }

        [HttpPost("user/login")]
        public async Task<IActionResult> Login(UserLoginDto loginDto)
        {
            var user = await _userRepository.CheckLogin(loginDto);

            if (user == null)
            {
                // Return a 401 Unauthorized status if the login fails
                return Unauthorized();
            }

            // If login is successful, create an instance of AuthUser
            var authUser = new AuthUser
            {
                EmailId = user.EmailId,
                // Set other properties as needed
                //Password = user.Password,
                Prefix = user.Prefix,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Specialization = user.Specialization,
                Mobile = user.Mobile,
                UserRole = user.UserRole
            };
            // Create an instance of AuthResponse and set AuthUser and Token
            var authResponse = new AuthResponse
            {
                AuthUser = authUser,
                Token = "TokenValue" // Set the token value here
            };
            // Return the AuthUser instance
            return Ok(authResponse);
        }
        //public async Task<IActionResult> Login(UserLoginDto loginDto)
        //{
        //    var user = await _userRepository.CheckLogin(loginDto);

        //    //var token = GenerateToken(user);
        //    //return Ok(new { Token = token, Username = user.Username, Role = user.UserRole });
        //    return Ok(new { email = user.EmailId, Role = user.UserRole });
        //}

        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Username)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }


}
