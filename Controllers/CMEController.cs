using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMEController : ControllerBase
    {
        private readonly ICMEService _repository;
        private readonly IWhatsAppNotificationService _whatsAppService;
        private readonly ILogger<CMEController> _logger;

        public CMEController(
            ICMEService repository,
            IWhatsAppNotificationService whatsAppService,
            ILogger<CMEController> logger = null)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _whatsAppService = whatsAppService ?? throw new ArgumentNullException(nameof(whatsAppService));
            _logger = logger;
        }

        // ================= GET ALL CMEs =================
        [HttpGet("cme")]
        public ActionResult<IEnumerable<CMEModel>> GetAllCME(
            [FromQuery] string cmeId = null,
            [FromQuery] string title = null,
            [FromQuery] string speciality = null,
            [FromQuery] string cmeCategories = null,
            [FromQuery] DateTime? startDateFrom = null,
            [FromQuery] DateTime? startDateTo = null,
            [FromQuery] int? creditsMin = null,
            [FromQuery] int? creditsMax = null,
            [FromQuery] string address = null,
            [FromQuery] string city = null,
            [FromQuery] string state = null,
            [FromQuery] string country = null,
            [FromQuery] string zipCode = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] string speakerNames = null,
            [FromQuery] string speakerSpecialities = null,
            [FromQuery] bool? isKeySpeaker = null,
            [FromQuery] string organizerName = null,
            [FromQuery] string organizerEmail = null
        )
        {
            _logger?.LogInformation($"[CME CONTROLLER] Querying CMEs. CMEId: '{cmeId}', Title: '{title}', Speciality: '{speciality}', City: '{city}'.");

            var result = _repository.GetAllCME(
                cmeId,
                title,
                speciality,
                cmeCategories,
                startDateFrom,
                startDateTo,
                creditsMin,
                creditsMax,
                address,
                city,
                state,
                country,
                zipCode,
                isActive,
                speakerNames,
                speakerSpecialities,
                isKeySpeaker,
                organizerName,
                organizerEmail
            );

            return Ok(result);
        }

        // ================= ADD CME (ADMIN) =================
        [HttpPost("admin/cme/add")]
        public IActionResult AddEvent([FromBody] CMEModel cmeEvent)
        {
            _logger?.LogInformation($"[CME CONTROLLER] Adding CME Event. Title: '{cmeEvent?.Title}', ID: '{cmeEvent?.CMEId}'.");

            if (cmeEvent == null)
            {
                _logger?.LogWarning("[CME CONTROLLER] AddEvent failed: Payload is null.");
                return BadRequest(new
                {
                    status = 400,
                    message = "Invalid CME payload."
                });
            }

            _repository.AddCME(cmeEvent);

            _logger?.LogInformation($"[CME CONTROLLER] CME Event added successfully. ID: '{cmeEvent.CMEId}', Title: '{cmeEvent.Title}'.");

            return Ok(new
            {
                status = 201,
                message = $"CME Event '{cmeEvent.Title}' (ID: {cmeEvent.CMEId}) added successfully.",
                cmeId = cmeEvent.CMEId,
                title = cmeEvent.Title
            });
        }

        // ================= UPDATE CME (ADMIN) =================
        [HttpPut("admin/cme/{cmeId}/update")]
        public IActionResult UpdateEvent(
            string cmeId,
            [FromBody] CMEUpdateDTO cmeUpdate)
        {
            _logger?.LogInformation($"[CME CONTROLLER] Updating CME Event ID: '{cmeId}'.");

            if (cmeUpdate == null)
            {
                _logger?.LogWarning($"[CME CONTROLLER] UpdateEvent failed for ID '{cmeId}': Update payload is null.");
                return BadRequest(new
                {
                    status = 400,
                    message = "Invalid update payload."
                });
            }

            var updated = _repository.UpdateCME(cmeId, cmeUpdate);

            if (!updated)
            {
                _logger?.LogWarning($"[CME CONTROLLER] UpdateEvent failed for ID '{cmeId}': Event not found or update modified 0 records.");
                return BadRequest(new
                {
                    status = 400,
                    message = $"Failed to update the CME Event for {cmeId}."
                });
            }

            _logger?.LogInformation($"[CME CONTROLLER] CME Event '{cmeId}' updated successfully.");

            return Ok(new
            {
                status = 200,
                message = $"CME Event updated successfully for {cmeId}."
            });
        }

        // ================= DELETE CME (ADMIN) =================
        [HttpDelete("admin/cme/{cmeId}/delete")]
        public IActionResult DeleteCME(string cmeId)
        {
            _logger?.LogInformation($"[CME CONTROLLER] Deleting CME Event ID: '{cmeId}'.");

            if (string.IsNullOrWhiteSpace(cmeId))
            {
                _logger?.LogWarning("[CME CONTROLLER] DeleteCME failed: CME ID parameter is missing.");
                return BadRequest(new
                {
                    status = 400,
                    message = "CME ID is required for deletion."
                });
            }

            var deleted = _repository.DeleteCME(cmeId, out string title);

            if (!deleted)
            {
                _logger?.LogWarning($"[CME CONTROLLER] DeleteCME failed: Event ID '{cmeId}' not found.");
                return NotFound(new
                {
                    status = 404,
                    message = $"CME Event with ID '{cmeId}' was not found."
                });
            }

            _logger?.LogInformation($"[CME CONTROLLER] CME Event '{title}' (ID: '{cmeId}') deleted successfully.");

            return Ok(new
            {
                status = 200,
                message = $"CME Event '{title}' (ID: {cmeId}) deleted successfully.",
                cmeId,
                title
            });
        }
    }
}