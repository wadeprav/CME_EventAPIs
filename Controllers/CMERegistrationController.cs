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
        public async Task<IActionResult> RegisterForCME([FromBody] RegistrationInfo registrationInfo)
        {
            try
            {
                // Implement the logic to register a user for a CME event
                bool registrationSuccess = await _cmeRegistrationService.RegisterUserForCME(registrationInfo);

                if (registrationSuccess)
                {
                    string message = $"CME Registration successful. CME: {registrationInfo.CMEId}. User: {registrationInfo.EmailId}";
                    EmailSender.SendEmail("CME Registration successful", message);
                    var successMessage = new { status = 201, message = message };
                    return Ok(successMessage);
                }
                else
                {
                    // The insertion failed
                    var errorMessage = new { status = 400, message = "Failed to register the CME for this user." };
                    return BadRequest(errorMessage);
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