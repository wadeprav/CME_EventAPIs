using CME.Services;
using CME.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly ForgotPasswordService _forgotPasswordService;

        public ForgotPasswordController(ForgotPasswordService forgotPasswordService)
        {
            _forgotPasswordService = forgotPasswordService;
        }

        [HttpPost("users/requestresetpasswordlink")]
        public async Task<IActionResult> RequestResetPassword(string email)
        {
            try
            {
                // Generate a reset token and send it to the user's email
                string resetToken = await _forgotPasswordService.GenerateResetToken(email);

                // Send an email with a link containing the resetToken
                // (You should implement this part)
                EmailSender.SendEmail("Password Reset sent", $"Reset token: {resetToken}");

                return Ok("Reset token sent to the email.");
            }
            catch (Exception ex)
            {
                // Handle exceptions here
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("users/resetpassword")]
        public async Task<IActionResult> ResetPassword(string email, string resetToken, string newPassword)
        {
            try
            {
                // Reset the user's password using the reset token
                bool resetSuccess = await _forgotPasswordService.ResetPassword(email, resetToken, newPassword);

                if (resetSuccess)
                {
                    // Send a success email notification
                    EmailSender.SendEmail("Password Reset Successful", "Your password has been successfully reset.");

                    return Ok("Password reset successful.");
                }
                else
                {
                    // Send an error email notification
                    EmailSender.SendEmail("Password Reset Failed", "Invalid reset token or email.");

                    return BadRequest("Invalid reset token or email.");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions here
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        //[HttpPost("users/forgotuserid")]
        //public async Task<IActionResult> ForgotUserId(string email)
        //{
        //    try
        //    {
        //        // Implement logic to retrieve the user's ID based on their email
        //        // You can use your user service to do this
        //        string userId = await _forgotPasswordService.GetUserIdByEmail(email);

        //        if (!string.IsNullOrEmpty(userId))
        //        {
        //            EmailSender.SendEmail("Username sent", $"Username: {userId}");
        //            return Ok(userId);
        //        }
        //        else
        //        {
        //            return NotFound("User not found for the provided email.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exceptions here
        //        return StatusCode(500, $"Internal Server Error: {ex.Message}");
        //    }
        //}
    }
}
