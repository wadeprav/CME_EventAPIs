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
        // ROUTE NAME KEPT SAME: registerCME
        // ======================================================
        [HttpPost("registerCME")]
        public async Task<IActionResult> RegisterForCME(
            [FromBody] CMERegistrationByUser registrationInfo)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    status = 400,
                    message = "Validation failed | Invalid registration data.",
                    errors = ModelState
                });

            try
            {
                await _cmeRegistrationService.RegisterUserForCME(registrationInfo);

                return Ok(new
                {
                    status = 201,
                    message = "CME registration completed successfully.",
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
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Internal server error during CME registration.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // GET CME REGISTRATION DETAILS
        // ROUTE NAME KEPT SAME: GetCMERegistrationByUserByCME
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
                        message = "No CME registrations found for the provided criteria.",
                        criteria = new { emailId, cmeId }
                    });

                return Ok(new
                {
                    status = 200,
                    message = "CME registration records retrieved successfully.",
                    count = result.Count,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Failed to retrieve CME registration records.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // UPDATE PAYMENT STATUS & ATTENDANCE
        // ROUTE NAME KEPT SAME: UpdateCMERegistration
        // ======================================================
        [HttpPatch("UpdateCMERegistration")]
        public async Task<IActionResult> UpdateStatus(
            [FromBody] UpdateCMEStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    status = 400,
                    message = "Validation failed | Invalid update request.",
                    errors = ModelState
                });

            try
            {
                await _cmeRegistrationService.UpdateStatusAndAttendance(dto);

                return Ok(new
                {
                    status = 200,
                    message = "CME registration status updated successfully.",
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
                    message = "Failed to update CME registration status.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // UPLOAD CERTIFICATE ATTACHMENTS
        // NEW CERTIFICATE CONTROLLER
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
                    message = "Certificate attachments uploaded successfully.",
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
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Failed to upload certificate attachments.",
                    detail = ex.Message
                });
            }
        }

        // ======================================================
        // DELETE CERTIFICATE ATTACHMENT
        // NEW CERTIFICATE CONTROLLER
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
                    message = "Certificate attachment deleted successfully.",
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
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = "Failed to delete certificate attachment.",
                    detail = ex.Message
                });
            }
        }
    }
}
