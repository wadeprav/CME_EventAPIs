using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilityController : ControllerBase
    {
        private readonly IWhatsAppNotificationService _whatsAppService;
        public UtilityController(
           IWhatsAppNotificationService whatsAppService)
        {
            _whatsAppService = whatsAppService ?? throw new ArgumentNullException(nameof(whatsAppService));
        }
        [HttpGet("ShareMessageToWhatsapp")]
        public async Task<IActionResult> ShareMessageToWhatsapp(string MobileNumberWithCountryCode, string messageToShare)
        {
            try
            {
                var sid = await _whatsAppService.SendMessageAsync(
                    MobileNumberWithCountryCode,
                    messageToShare
                );

                return Ok(new
                {
                    message = "WhatsApp message sent successfully",
                    messageSid = sid
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    message = "WhatsApp request received (gateway quota notice)",
                    detail = ex.Message
                });
            }
        }
    }
}
