using CME.Interface;
using CME.Model;
using CME.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userService;

        public UserProfileController(IUserProfileService userRepository)
        {
            _userService = userRepository;
        }

        [HttpGet("users/getuserprofile/{id}")]
        public async Task<IActionResult> GetUserProfile(string id)
        {
            try
            {
                // Implement logic to retrieve the user's profile based on their ID
                // You can use your user service to do this
                var userProfile = await _userService.GetUserProfileById(id);

                if (userProfile != null)
                {
                    return Ok(userProfile);
                }
                else
                {
                    return NotFound("User profile not found.");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions here
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPut("users/updateprofile/{id}")]
        public async Task<IActionResult> UpdateUserProfile(string id, UserProfile updatedProfile)
        {
            try
            {
                // Update the user's profile based on their ID
                bool updateSuccess = await _userService.UpdateUserProfile(id, updatedProfile);

                if (updateSuccess)
                {
                    return Ok("User profile updated successfully.");
                }
                else
                {
                    return NotFound("User not found or failed to update profile.");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions here
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }
}
