using CME.Services;
using CME.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly ForgotPasswordService _forgotPasswordService;
        private readonly ILogger<ForgotPasswordController> _logger;

        public ForgotPasswordController(
            ForgotPasswordService forgotPasswordService,
            ILogger<ForgotPasswordController> logger = null)
        {
            _forgotPasswordService = forgotPasswordService ?? throw new ArgumentNullException(nameof(forgotPasswordService));
            _logger = logger;
        }

        [HttpPost("users/requestresetpasswordlink")]
        public async Task<IActionResult> RequestResetPassword(string email)
        {
            _logger?.LogInformation($"[FORGOT PASSWORD CONTROLLER] Password reset link requested for Email: '{email}'.");

            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger?.LogWarning("[FORGOT PASSWORD CONTROLLER] RequestResetPassword failed: Email parameter is missing.");
                    return BadRequest("Email address is required.");
                }

                string resetToken = await _forgotPasswordService.GenerateResetToken(email);

                var subject = "🔒 Password Reset Request | CME Portal";
                var htmlBody = EmailTemplates.BuildPasswordResetTokenEmail(email, resetToken);

                EmailSender.SendEmail(subject, htmlBody);
                AppFileLogger.LogDetail("PASSWORD_RESET_TOKEN", $"Token generated for {email}", $"Reset Token: {resetToken}");

                _logger?.LogInformation($"[FORGOT PASSWORD CONTROLLER] Reset token generated and email dispatched for Email: '{email}'. Token: '{resetToken}'.");

                return Ok($"Reset token sent to the email. Reset token: {resetToken}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[FORGOT PASSWORD CONTROLLER] Exception in RequestResetPassword for Email '{email}': {ex.Message}");
                AppFileLogger.LogDetail("FORGOT_PASSWORD_ERROR", $"Exception for {email}", ex.Message, ex);
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("users/resetpassword")]
        public async Task<IActionResult> ResetPassword(string email, string resetToken, string newPassword)
        {
            _logger?.LogInformation($"[FORGOT PASSWORD CONTROLLER] Reset password submission for Email: '{email}', ResetToken: '{resetToken}'.");

            try
            {
                bool resetSuccess = await _forgotPasswordService.ResetPassword(email, resetToken, newPassword);

                if (resetSuccess)
                {
                    var subject = "✅ Password Successfully Changed | CME Portal";
                    var htmlBody = EmailTemplates.BuildPasswordResetSuccessEmail(email);

                    EmailSender.SendEmail(subject, htmlBody);
                    AppFileLogger.LogDetail("PASSWORD_RESET_SUCCESS", $"Password reset succeeded for {email}", $"Account password updated successfully.");

                    _logger?.LogInformation($"[FORGOT PASSWORD CONTROLLER] Password reset succeeded for Email: '{email}'.");
                    return Ok("Password reset successful.");
                }
                else
                {
                    var subject = "⚠️ Failed Password Reset Attempt | CME Portal";
                    var htmlBody = EmailTemplates.BuildPasswordResetFailedEmail(email);

                    EmailSender.SendEmail(subject, htmlBody);
                    AppFileLogger.LogDetail("PASSWORD_RESET_FAILED", $"Password reset failed for {email}", $"Invalid or expired reset token provided.");

                    _logger?.LogWarning($"[FORGOT PASSWORD CONTROLLER] Password reset failed for Email: '{email}'. Invalid reset token or email mismatch.");
                    return BadRequest("Invalid reset token or email.");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[FORGOT PASSWORD CONTROLLER] Exception in ResetPassword for Email '{email}': {ex.Message}");
                AppFileLogger.LogDetail("RESET_PASSWORD_ERROR", $"Exception for {email}", ex.Message, ex);
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }
}
