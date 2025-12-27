using CME.Interface;
using CME.Model;
using CME.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eyematters_dotnetcore_backend_apis_mongo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userRepository;

        public UserController(IUserService userRepository)
        {
            _userRepository = userRepository;
        }
        //[Authorize]
        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            var users = await _userRepository.GetAll();
            return Ok(users);
        }
        [HttpGet("GetUser")]
        public async Task<ActionResult<User>> GetUser(
     [FromQuery] string? id,
     [FromQuery] string? email)
        {
            if (string.IsNullOrEmpty(id) && string.IsNullOrEmpty(email))
                return BadRequest("Either id or email is required");

            var user = await _userRepository.GetUser(id, email);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost("/user/signup")]
        public async Task<IActionResult> Create(User user)
        {
            await _userRepository.Create(user);
            EmailSender.SendEmail("User registration successful", "User registration successful.");

            return Ok(new
            {
                status = 201,
                message = $"User signup is successful for '{user.Email}'.",
                Id = user.Id
            });
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, User userIn)
        {
            try
            {
                var existingUser = await _userRepository.GetUser(id);

                if (existingUser == null)
                {
                    return NotFound(new { message = "User not found." });
                }

                userIn.Id = existingUser.Id;

                await _userRepository.Update(userIn);

                return Ok(new { message = "User updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while updating the user.",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userRepository.GetUser(id);

            if (user == null)
            {
                return NotFound();
            }

            await _userRepository.Delete(user.Id);
            EmailSender.SendEmail($"User {user.Id} delete successful", "User deleted successfully.");

            return NoContent();
        }

    }
}