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
                var htmlBody = $@"
                <div style='font-family:Arial,sans-serif; background-color:#f4f6f8; padding:30px;'>
                    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:8px; padding:30px; box-shadow:0 4px 12px rgba(0,0,0,0.08);'>
                        <h2 style='color:#0b5ed7;'>🔑 Password Reset Request</h2>
                        <p>Hello,</p>
                        <p>We received a request to reset your password for your CME Management account (<strong>{email}</strong>).</p>
                        <div style='background:#f8fafc; border:1px solid #e1e5ea; padding:15px; border-radius:6px; margin:20px 0;'>
                            <p style='margin:0 0 10px;'><strong>Your Security Reset Token:</strong></p>
                            <code style='font-size:18px; font-weight:bold; color:#0b5ed7; background:#e7f0ff; padding:8px 12px; border-radius:4px; display:inline-block;'>{resetToken}</code>
                        </div>
                        <p><strong>Instructions:</strong></p>
                        <ul>
                            <li>Use the reset token above in the password reset form or API call.</li>
                            <li>If you did not request this password reset, please ignore this email or contact support immediately.</li>
                        </ul>
                        <p style='margin-top:20px; font-size:13px; color:#666;'>
                            Requested On: {DateTime.UtcNow:dd MMM yyyy hh:mm tt} UTC<br>
                            CME Platform Support Team
                        </p>
                    </div>
                </div>";

                EmailSender.SendEmail(subject, htmlBody);

                _logger?.LogInformation($"[FORGOT PASSWORD CONTROLLER] Reset token generated and email dispatched for Email: '{email}'. Token: '{resetToken}'.");

                return Ok($"Reset token sent to the email. Reset token: {resetToken}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[FORGOT PASSWORD CONTROLLER] Exception in RequestResetPassword for Email '{email}': {ex.Message}");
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
                    var htmlBody = $@"
                    <div style='font-family:Arial,sans-serif; background-color:#f4f6f8; padding:30px;'>
                        <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:8px; padding:30px; box-shadow:0 4px 12px rgba(0,0,0,0.08);'>
                            <h2 style='color:#198754;'>✅ Password Reset Successful</h2>
                            <p>Hello,</p>
                            <p>The password for your CME account (<strong>{email}</strong>) was successfully updated on <strong>{DateTime.UtcNow:dd MMM yyyy hh:mm tt} UTC</strong>.</p>
                            <p>You can now log in using your new credentials.</p>
                            <p style='color:#dc3545; font-size:13px;'>If you did not perform this password change, please contact administrator support immediately.</p>
                            <p style='margin-top:20px; font-size:13px; color:#666;'>
                                CME Platform Security Team
                            </p>
                        </div>
                    </div>";

                    EmailSender.SendEmail(subject, htmlBody);

                    _logger?.LogInformation($"[FORGOT PASSWORD CONTROLLER] Password reset succeeded for Email: '{email}'.");
                    return Ok("Password reset successful.");
                }
                else
                {
                    var subject = "⚠️ Failed Password Reset Attempt | CME Portal";
                    var htmlBody = $@"
                    <div style='font-family:Arial,sans-serif; background-color:#f4f6f8; padding:30px;'>
                        <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:8px; padding:30px; box-shadow:0 4px 12px rgba(0,0,0,0.08);'>
                            <h2 style='color:#dc3545;'>⚠️ Password Reset Failed</h2>
                            <p>Hello,</p>
                            <p>An attempt to reset the password for account <strong>{email}</strong> failed due to an invalid or expired reset token.</p>
                            <p>Timestamp: {DateTime.UtcNow:dd MMM yyyy hh:mm tt} UTC</p>
                            <p>Please request a new reset token if you need to reset your password.</p>
                        </div>
                    </div>";

                    EmailSender.SendEmail(subject, htmlBody);

                    _logger?.LogWarning($"[FORGOT PASSWORD CONTROLLER] Password reset failed for Email: '{email}'. Invalid reset token or email mismatch.");
                    return BadRequest("Invalid reset token or email.");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[FORGOT PASSWORD CONTROLLER] Exception in ResetPassword for Email '{email}': {ex.Message}");
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }
}
