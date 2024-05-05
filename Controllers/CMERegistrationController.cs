using CME.Interfaces;
using CME.Model;
using CME.Services;
using CME.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMERegistrationController : ControllerBase
    {
        private readonly ICMERegistrationService _cmeRegistrationService;

        public CMERegistrationController(ICMERegistrationService cmeRegistrationService)
        {
            _cmeRegistrationService = cmeRegistrationService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterForCME(string cmeId, [FromBody] RegistrationInfo registrationInfo)
        {
            try
            {
                // Implement the logic to register a user for a CME event
                bool registrationSuccess = await _cmeRegistrationService.RegisterUserForCME(cmeId, registrationInfo);

                if (registrationSuccess)
                {
                    EmailSender.SendEmail($"Registration done:{cmeId}", $"CME: {cmeId}, user:{registrationInfo.EmailId}");

                    return Ok("Registration successful.");
                }
                else
                {
                    return BadRequest("Registration failed.");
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
