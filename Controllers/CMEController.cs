using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public CMEController(
           ICMEService repository,
           IWhatsAppNotificationService whatsAppService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _whatsAppService = whatsAppService ?? throw new ArgumentNullException(nameof(whatsAppService));
        }
        //[HttpGet("test/whatsapp")]
        //public async Task<IActionResult> TestWhatsApp(string MobileNumberWithCountryCode)
        //{
        //    var sid = await _whatsAppService.SendMessageAsync(
        //        MobileNumberWithCountryCode,
        //        "Hello from CME WhatsApp 🚀"
        //    );

        //    return Ok(new
        //    {
        //        message = "WhatsApp message sent successfully",
        //        messageSid = sid
        //    });
        //}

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
        //[Authorize]
        [HttpPost("admin/cme/add")]
        public IActionResult AddEvent([FromBody] CMEModel cmeEvent)
        {
            if (cmeEvent == null)
                return BadRequest(new
                {
                    status = 400,
                    message = "Invalid CME payload."
                });

            _repository.AddCME(cmeEvent);

            return Ok(new
            {
                status = 201,
                message = $"CME Event '{cmeEvent.Title}' (ID: {cmeEvent.CMEId}) added successfully.",
                cmeId = cmeEvent.CMEId,
                title = cmeEvent.Title
            });
        }

        // ================= UPDATE CME (ADMIN) =================
        //[Authorize]
        [HttpPut("admin/cme/{cmeId}/update")]
        public IActionResult UpdateEvent(
            string cmeId,
            [FromBody] CMEUpdateDTO cmeUpdate)
        {
            if (cmeUpdate == null)
                return BadRequest(new
                {
                    status = 400,
                    message = "Invalid update payload."
                });

            var updated = _repository.UpdateCME(cmeId, cmeUpdate);

            if (!updated)
                return BadRequest(new
                {
                    status = 400,
                    message = $"Failed to update the CME Event for {cmeId}."
                });

            return Ok(new
            {
                status = 200,
                message = $"CME Event updated successfully for {cmeId}."
            });
        }

        // ================= DELETE CME (ADMIN) =================
      //  [Authorize]
        [HttpDelete("admin/cme/{cmeId}/delete")]
        public IActionResult DeleteCME(string cmeId)
        {
            if (string.IsNullOrWhiteSpace(cmeId))
                return BadRequest(new
                {
                    status = 400,
                    message = "CME ID is required for deletion."
                });

            var deleted = _repository.DeleteCME(cmeId, out string title);

            if (!deleted)
                return NotFound(new
                {
                    status = 404,
                    message = $"CME Event with ID '{cmeId}' was not found."
                });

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