using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
            _cmeRegistrationService = cmeRegistrationService
                ?? throw new ArgumentNullException(nameof(cmeRegistrationService));
        }

        // ======================================================
        // REGISTER USER FOR CME
        // ======================================================
        //[Authorize]
        [HttpPost("registerCME")]
        public async Task<IActionResult> RegisterForCME(
            [FromBody] CMERegistrationByUser registrationInfo)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    status = 400,
                    message = $"Validation failed for CME registration. " +
                              $"CMEId: '{registrationInfo?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{registrationInfo?.EmailId ?? "N/A"}'.",
                    errors = ModelState
                });

            await _cmeRegistrationService.RegisterUserForCME(registrationInfo);

            return Ok(new
            {
                status = 201,
                message = $"Registration Successful!\nYour registration for {registrationInfo.CMEId} has been confirmed.",
                data = new
                {
                    cmeId = registrationInfo.CMEId,
                    emailId = registrationInfo.EmailId,
                    registeredOn = DateTime.UtcNow
                }
            });
        }

        // ======================================================
        // GET CME REGISTRATION DETAILS
        // ======================================================
        [HttpGet("GetCMERegistrationByUserByCME")]
        public async Task<IActionResult> GetByUser(
            [FromQuery] string emailId,
            [FromQuery] string cmeId)
        {
            var result = await _cmeRegistrationService
                .GetCMERegistrationByUserByCME(emailId, cmeId);

            if (result == null || result.Count == 0)
                return NotFound(new
                {
                    status = 404,
                    message = $"No CME registrations found. " +
                              $"CMEId: '{cmeId}', EmailId: '{emailId}'."
                });

            return Ok(new
            {
                status = 200,
                message = $"CME registration records retrieved successfully. " +
                          $"CMEId: '{cmeId}', EmailId: '{emailId}'.",
                count = result.Count,
                data = result
            });
        }

        // ======================================================
        // UPDATE PAYMENT STATUS & ATTENDANCE
        // ======================================================
        //[Authorize]
        [HttpPut("UpdateCMERegistration")]
        [HttpPatch("UpdateCMERegistration")]
        [HttpPost("UpdateCMERegistration")]
        public async Task<IActionResult> UpdateStatus(
            [FromBody] UpdateCMEStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    status = 400,
                    message = $"Validation failed while updating CME registration. " +
                              $"CMEId: '{dto?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{dto?.EmailId ?? "N/A"}'.",
                    errors = ModelState
                });

            await _cmeRegistrationService.UpdateStatusAndAttendance(dto);

            return Ok(new
            {
                status = 200,
                message = $"CME registration updated successfully. " +
                          $"CMEId: '{dto.CMEId}', " +
                          $"EmailId: '{dto.EmailId}'.",
                data = new
                {
                    cmeId = dto.CMEId,
                    emailId = dto.EmailId,
                    paymentStatus = dto.PaymentStatus,
                    modeOfPayment = dto.ModeOfPayment,
                    isCMEAttended = dto.IsCMEAttended,
                    updatedOn = DateTime.UtcNow
                }
            });
        }

        // ======================================================
        // UPLOAD CERTIFICATE ATTACHMENTS
        // ======================================================
        [Authorize]
        [HttpPost("UploadCertificateAttachments")]
        public async Task<IActionResult> UploadCertificateAttachments(
            [FromForm] string cmeId,
            [FromForm] string emailId,
            [FromForm] string certificateNumber,
            [FromForm] IFormFileCollection files)
        {
            await _cmeRegistrationService.AddCertificateAttachmentsAsync(
                cmeId,
                emailId,
                certificateNumber,
                files
            );

            return Ok(new
            {
                status = 200,
                message = $"Certificate attachments uploaded successfully. " +
                          $"CMEId: '{cmeId}', EmailId: '{emailId}'.",
                data = new
                {
                    cmeId,
                    emailId,
                    certificateNumber,
                    uploadedFileCount = files.Count,
                    uploadedOn = DateTime.UtcNow
                }
            });
        }

        // ======================================================
        // DELETE CERTIFICATE ATTACHMENT
        // ======================================================
        [Authorize]
        [HttpDelete("DeleteCertificateAttachment")]
        public async Task<IActionResult> DeleteCertificateAttachment(
            [FromQuery] string cmeId,
            [FromQuery] string emailId,
            [FromQuery] string certificateNumber,
            [FromQuery] string fileName)
        {
            await _cmeRegistrationService.DeleteCertificateAttachmentAsync(
                cmeId,
                emailId,
                certificateNumber,
                fileName
            );

            return Ok(new
            {
                status = 200,
                message = $"Certificate attachment deleted successfully. " +
                          $"CMEId: '{cmeId}', EmailId: '{emailId}'.",
                data = new
                {
                    cmeId,
                    emailId,
                    certificateNumber,
                    deletedFileName = fileName,
                    deletedOn = DateTime.UtcNow
                }
            });
        }
    }
}
