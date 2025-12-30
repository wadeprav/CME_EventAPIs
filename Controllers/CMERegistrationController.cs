using CME.Interfaces;
using CME.Model;
using CME.Services;
using CME.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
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
        
        [Authorize]
        [HttpPost("registerCME")]
        public async Task<IActionResult> RegisterForCME([FromBody] CMERegistrationByUser registrationInfo)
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
        /// <summary>
        /// Get CME registration details by user email
        /// </summary>
        [HttpGet("GetCMERegistrationByUserByCME")]
        public async Task<ActionResult<List<CMERegistrationByUser>>> GetByUser(
                [FromQuery] string? emailId,
                [FromQuery] string? cmeId)
        {
            var result = await _cmeRegistrationService
                .GetCMERegistrationByUserByCME(emailId, cmeId);

            if (result == null || result.Count == 0)
                return NotFound("No CME registrations found");

            return Ok(result);
        }

        [Authorize]
        [HttpPatch("UpdateCMERegistration")]
        public async Task<IActionResult> UpdateStatus(
            [FromBody] UpdateCMEStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _cmeRegistrationService.UpdateStatusAndAttendance(dto);

            if (!updated)
                return NotFound($"Registration or payment not found for {dto.CMEId}.{dto.EmailId}");

            return Ok($"Status updated successfully for CME- {dto.CMEId}. Email- {dto.EmailId}");
        }
    }
}