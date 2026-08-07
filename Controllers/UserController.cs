using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userRepository;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userRepository, ILogger<UserController> logger = null)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _logger = logger;
        }

        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            _logger?.LogInformation("[USER CONTROLLER] Requesting directory listing of all users.");
            var users = await _userRepository.GetAll();
            return Ok(users);
        }

        [HttpGet("GetUser")]
        public async Task<ActionResult<User>> GetUser(
            [FromQuery] string? id,
            [FromQuery] string? email)
        {
            _logger?.LogInformation($"[USER CONTROLLER] GetUser lookup. ID: '{id ?? "N/A"}', Email: '{email ?? "N/A"}'.");

            if (string.IsNullOrEmpty(id) && string.IsNullOrEmpty(email))
            {
                _logger?.LogWarning("[USER CONTROLLER] GetUser failed: Both ID and Email query parameters are null or empty.");
                return BadRequest("Either id or email is required.");
            }

            var user = await _userRepository.GetUser(id, email);

            if (user == null)
            {
                _logger?.LogWarning($"[USER CONTROLLER] User not found. ID: '{id}', Email: '{email}'.");
                return NotFound();
            }

            return Ok(user);
        }

        [HttpPost("/user/signup")]
        public async Task<IActionResult> Create(User user)
        {
            _logger?.LogInformation($"[USER CONTROLLER] Initiating user registration. Email: '{user?.Email}', Name: '{user?.Prefix} {user?.FirstName} {user?.LastName}'.");

            if (user == null)
            {
                _logger?.LogWarning("[USER CONTROLLER] Signup payload is null.");
                return BadRequest("User signup payload is required.");
            }

            try
            {
                await _userRepository.Create(user);

                _logger?.LogInformation($"[USER CONTROLLER] User signup successful. User ID: '{user.Id}', Email: '{user.Email}'.");

                return Ok(new
                {
                    status = 201,
                    message = "Registration Successful!\nYour account is pending administrator approval. Please wait for activation.",
                    Id = user.Id
                });
            }
            catch (ArgumentException argEx)
            {
                _logger?.LogWarning($"[USER CONTROLLER] Signup validation failed: {argEx.Message}");
                return BadRequest(new { message = argEx.Message });
            }
            catch (InvalidOperationException dupEx)
            {
                _logger?.LogWarning($"[USER CONTROLLER] Signup failed: {dupEx.Message}");
                return BadRequest(new { message = dupEx.Message });
            }
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, User userIn)
        {
            _logger?.LogInformation($"[USER CONTROLLER] Updating user ID: '{id}'.");
            try
            {
                var existingUser = await _userRepository.GetUser(id);

                if (existingUser == null)
                {
                    _logger?.LogWarning($"[USER CONTROLLER] Update failed: User ID '{id}' not found.");
                    return NotFound(new { message = "User not found." });
                }

                userIn.Id = existingUser.Id;
                await _userRepository.Update(userIn);

                _logger?.LogInformation($"[USER CONTROLLER] User ID '{id}' updated successfully.");
                return Ok(new { message = "User updated successfully." });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[USER CONTROLLER] Exception while updating user ID '{id}': {ex.Message}");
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
            _logger?.LogInformation($"[USER CONTROLLER] Deleting user ID: '{id}'.");
            var user = await _userRepository.GetUser(id);

            if (user == null)
            {
                _logger?.LogWarning($"[USER CONTROLLER] Delete failed: User ID '{id}' not found.");
                return NotFound();
            }

            await _userRepository.Delete(user.Id);
            _logger?.LogInformation($"[USER CONTROLLER] User ID '{id}' (Email: {user.Email}) deleted successfully.");

            AppFileLogger.LogDetail("USER_DELETED", $"User ID '{id}' ({user.Email}) deleted", $"User account '{user.Id}' deleted from system.");

            try
            {
                var htmlBody = EmailTemplates.BuildUserAccountDeleteEmail(user);
                EmailSender.SendEmail($"User Account Deleted: {user.Email}", htmlBody);
            }
            catch (Exception ex)
            {
                AppFileLogger.LogDetail("EMAIL_ERROR", $"Failed to send deletion email for user {user.Id}", ex.Message, ex);
            }

            return NoContent();
        }
    }
}