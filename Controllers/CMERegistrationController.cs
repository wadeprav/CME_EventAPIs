using CME.Interfaces;
using CME.Model;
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
            _cmeRegistrationService = cmeRegistrationService;
        }

        // ======================================================
        // REGISTER USER FOR CME
        // ======================================================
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

            try
            {
                await _cmeRegistrationService.RegisterUserForCME(registrationInfo);

                return Ok(new
                {
                    status = 201,
                    message = $"CME registration completed successfully. " +
                              $"CMEId: '{registrationInfo.CMEId}', " +
                              $"EmailId: '{registrationInfo.EmailId}'.",
                    data = new
                    {
                        cmeId = registrationInfo.CMEId,
                        emailId = registrationInfo.EmailId,
                        registeredOn = DateTime.UtcNow
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = $"CME registration failed. " +
                              $"CMEId: '{registrationInfo?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{registrationInfo?.EmailId ?? "N/A"}'. " +
                              $"Reason: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Internal server error during CME registration. " +
                              $"CMEId: '{registrationInfo?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{registrationInfo?.EmailId ?? "N/A"}'.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // GET CME REGISTRATION DETAILS
        // ======================================================
        [HttpGet("GetCMERegistrationByUserByCME")]
        public async Task<IActionResult> GetByUser(
            [FromQuery] string emailId,
            [FromQuery] string cmeId)
        {
            try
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
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to retrieve CME registration records. " +
                              $"CMEId: '{cmeId}', EmailId: '{emailId}'.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // UPDATE PAYMENT STATUS & ATTENDANCE
        // ======================================================
        [HttpPut("UpdateCMERegistration")]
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

            try
            {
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
                        isCMEAttended = dto.IsCMEAttended,
                        updatedOn = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to update CME registration. " +
                              $"CMEId: '{dto?.CMEId ?? "N/A"}', " +
                              $"EmailId: '{dto?.EmailId ?? "N/A"}'.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // UPLOAD CERTIFICATE ATTACHMENTS
        // ======================================================
        [HttpPost("UploadCertificateAttachments")]
        public async Task<IActionResult> UploadCertificateAttachments(
            [FromForm] string cmeId,
            [FromForm] string emailId,
            [FromForm] string certificateNumber,
            [FromForm] IFormFileCollection files)
        {
            try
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = $"Certificate upload failed. " +
                              $"CMEId: '{cmeId}', EmailId: '{emailId}'. " +
                              $"Reason: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to upload certificate attachments. " +
                              $"CMEId: '{cmeId}', EmailId: '{emailId}'.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // DELETE CERTIFICATE ATTACHMENT
        // ======================================================
        [HttpDelete("DeleteCertificateAttachment")]
        public async Task<IActionResult> DeleteCertificateAttachment(
            [FromQuery] string cmeId,
            [FromQuery] string emailId,
            [FromQuery] string certificateNumber,
            [FromQuery] string fileName)
        {
            try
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = $"Certificate deletion failed. " +
                              $"CMEId: '{cmeId}', EmailId: '{emailId}'. " +
                              $"Reason: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to delete certificate attachment. " +
                              $"CMEId: '{cmeId}', EmailId: '{emailId}'.",
                    detail = ex.Message
                });
            }
        }
    }
}
