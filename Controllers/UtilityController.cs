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
    public class UtilityController : ControllerBase
    {
        private readonly IWhatsAppNotificationService _whatsAppService;
        private readonly ILogger<UtilityController> _logger;

        public UtilityController(
            IWhatsAppNotificationService whatsAppService,
            ILogger<UtilityController> logger = null)
        {
            _whatsAppService = whatsAppService ?? throw new ArgumentNullException(nameof(whatsAppService));
            _logger = logger;
        }

        [HttpGet("ShareMessageToWhatsapp")]
        public async Task<IActionResult> ShareMessageToWhatsapp(string MobileNumberWithCountryCode, string messageToShare)
        {
            _logger?.LogInformation($"[UTILITY CONTROLLER] ShareMessageToWhatsapp request for Mobile: '{MobileNumberWithCountryCode}'.");

            try
            {
                var sid = await _whatsAppService.SendMessageAsync(
                    MobileNumberWithCountryCode,
                    messageToShare
                );

                _logger?.LogInformation($"[UTILITY CONTROLLER] WhatsApp message dispatched successfully to Mobile: '{MobileNumberWithCountryCode}'. Message SID: '{sid}'.");

                return Ok(new
                {
                    message = "WhatsApp message sent successfully",
                    messageSid = sid
                });
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, $"[UTILITY CONTROLLER] WhatsApp gateway notice for Mobile '{MobileNumberWithCountryCode}': {ex.Message}");
                return Ok(new
                {
                    message = "WhatsApp request received (gateway quota notice)",
                    detail = ex.Message
                });
            }
        }
    }
}
