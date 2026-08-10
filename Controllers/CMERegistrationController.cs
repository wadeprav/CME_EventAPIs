using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<CMERegistrationController> _logger;

        public CMERegistrationController(
            ICMERegistrationService cmeRegistrationService,
            ILogger<CMERegistrationController> logger = null)
        {
            _cmeRegistrationService = cmeRegistrationService
                ?? throw new ArgumentNullException(nameof(cmeRegistrationService));
            _logger = logger;
        }

        // ======================================================
        // REGISTER USER FOR CME
        // ======================================================
        [HttpPost("registerCME")]
        public async Task<IActionResult> RegisterForCME(
            [FromBody] CMERegistrationByUser registrationInfo)
        {
            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Processing CME Registration. CMEId: '{registrationInfo?.CMEId}', Email: '{registrationInfo?.EmailId}'.");

            if (!ModelState.IsValid)
            {
                _logger?.LogWarning($"[CME REGISTRATION CONTROLLER] RegisterForCME model validation failed for CMEId: '{registrationInfo?.CMEId}', Email: '{registrationInfo?.EmailId}'.");
                return BadRequest(new
                {
                    status = 400,
                    message = $"Validation failed for CME registration. " +
                              $"CMEId: '{registrationInfo?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{registrationInfo?.EmailId ?? "N/A"}'.",
                    errors = ModelState
                });
            }

            await _cmeRegistrationService.RegisterUserForCME(registrationInfo);

            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] CME Registration confirmed. CMEId: '{registrationInfo.CMEId}', Email: '{registrationInfo.EmailId}'.");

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
            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Querying CME Registration. Email: '{emailId}', CMEId: '{cmeId}'.");

            var result = await _cmeRegistrationService
                .GetCMERegistrationByUserByCME(emailId, cmeId);

            if (result == null || result.Count == 0)
            {
                _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] GetByUser returned no records for Email: '{emailId}', CMEId: '{cmeId}'.");
                return Ok(new
                {
                    status = 200,
                    message = $"No registration found. CMEId: '{cmeId ?? "N/A"}', EmailId: '{emailId ?? "N/A"}'.",
                    count = 0,
                    data = new List<CMERegistrationByUser>()
                });
            }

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
        [HttpPut("UpdateCMERegistration")]
        [HttpPatch("UpdateCMERegistration")]
        [HttpPost("UpdateCMERegistration")]
        public async Task<IActionResult> UpdateStatus(
            [FromBody] UpdateCMEStatusDto dto)
        {
            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Updating Registration status. CMEId: '{dto?.CMEId}', Email: '{dto?.EmailId}', PaymentStatus: '{dto?.PaymentStatus}', Attended: '{dto?.IsCMEAttended}'.");

            if (!ModelState.IsValid)
            {
                _logger?.LogWarning($"[CME REGISTRATION CONTROLLER] UpdateStatus validation failed for CMEId: '{dto?.CMEId}', Email: '{dto?.EmailId}'.");
                return BadRequest(new
                {
                    status = 400,
                    message = $"Validation failed while updating CME registration. " +
                              $"CMEId: '{dto?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{dto?.EmailId ?? "N/A"}'.",
                    errors = ModelState
                });
            }

            try
            {
                var updatedRecord = await _cmeRegistrationService.UpdateStatusAndAttendance(dto);

                _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Registration updated successfully in database. CMEId: '{dto.CMEId}', Email: '{dto.EmailId}'.");

                return Ok(new
                {
                    status = 200,
                    message = $"CME registration updated successfully. " +
                              $"CMEId: '{dto.CMEId}', " +
                              $"EmailId: '{dto.EmailId}'.",
                    data = updatedRecord
                });
            }
            catch (InvalidOperationException invEx)
            {
                _logger?.LogWarning($"[CME REGISTRATION CONTROLLER] UpdateStatus invalid operation: {invEx.Message}");
                return BadRequest(new
                {
                    status = 400,
                    message = invEx.Message,
                    detail = invEx.Message
                });
            }
            catch (Exception ex)
            {
                _logger?.LogWarning($"[CME REGISTRATION CONTROLLER] UpdateStatus exception: {ex.Message}");
                return BadRequest(new
                {
                    status = 400,
                    message = ex.Message,
                    detail = ex.Message
                });
            }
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
            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Uploading Certificate Attachments. CMEId: '{cmeId}', Email: '{emailId}', Certificate#: '{certificateNumber}', FileCount: {files?.Count}.");

            await _cmeRegistrationService.AddCertificateAttachmentsAsync(
                cmeId,
                emailId,
                certificateNumber,
                files
            );

            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Certificate attachments uploaded successfully for Certificate#: '{certificateNumber}'.");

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
                    uploadedFileCount = files?.Count ?? 0,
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
            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Deleting Certificate Attachment. CMEId: '{cmeId}', Email: '{emailId}', Certificate#: '{certificateNumber}', FileName: '{fileName}'.");

            await _cmeRegistrationService.DeleteCertificateAttachmentAsync(
                cmeId,
                emailId,
                certificateNumber,
                fileName
            );

            _logger?.LogInformation($"[CME REGISTRATION CONTROLLER] Certificate attachment '{fileName}' deleted successfully.");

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
