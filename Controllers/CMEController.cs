using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using CME.Model;
using CME.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using CME.Utilities;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMEController : ControllerBase
    {
        private readonly ICMEService _repository;

        public CMEController(ICMEService repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        //[HttpGet]
        //public ActionResult<IEnumerable<CMEEvent>> GetAllEvents()
        //{
        //    var events = _repository.GetAllEvents();
        //    return Ok(events);
        //}
        [HttpGet("cme")]
        public ActionResult<IEnumerable<Model.CMEModel>> GetAllCME([FromQuery] string location = null)
        {
            var events = _repository.GetAllCME(location);
            return Ok(events);
        }
        [HttpGet("cme/{cme_id}")]
        public ActionResult<Model.CMEModel> GetEventById(string cme_id)
        {
            var cmeEvent = _repository.GetCMEByCmeId(cme_id);
            if (cmeEvent == null)
            {
                return NotFound();
            }
            return Ok(cmeEvent);
        }

        [HttpPost("admin/cme/add")]
        public IActionResult AddEvent([FromBody] Model.CMEModel cmeEvent)
        {
            if (cmeEvent == null)
            {
                return BadRequest();
            }

            bool insertResult = _repository.AddCME(cmeEvent);

            if (insertResult)
            {
                // The insertion was successful
                EmailSender.SendEmail("CME Event added successfully.", "CME Event added successfully.");

                var successMessage = new { status = 201, message = "CME Event added successfully." };
                return Ok(successMessage);
            }
            else
            {
                // The insertion failed
                var errorMessage = new { status = 400, message = "Failed to add the CME Event." };
                return BadRequest(errorMessage);
            }
        }

        [HttpPut("admin/cme/edit/{id}")]
        public async Task<IActionResult> UpdateEvent(string id, [FromBody] Model.CMEModel cmeEvent)
        {
            if (cmeEvent == null || id != cmeEvent.CMEId)
            {
                return BadRequest();
            }

            var existingEvent = _repository.GetCMEByCmeId(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            var updateResult = _repository.UpdateCME(id, cmeEvent);

            if (updateResult)
            {
                // The update was successful
                var successMessage = new { status = 200, message = "CME Event updated successfully." };
                return Ok(successMessage);
            }
            else
            {
                // The update failed
                var errorMessage = new { status = 400, message = "Failed to update the CME." };
                return BadRequest(errorMessage);
            }
        }

        [HttpDelete("admin/cme/delete/{id}")]
        public IActionResult DeleteEvent(string id)
        {
            var existingEvent = _repository.GetCMEByCmeId(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            var deleteResult = _repository.DeleteCME(id);

            if (deleteResult)
            {
                // The delete was successful
                EmailSender.SendEmail($"CME Event {id} deleted successfully.", $"CME Event {id} deleted successfully.");
                var successMessage = new { status = 200, message = "Event deleted successfully." };
                return Ok(successMessage);
            }
            else
            {
                // The delete failed
                var errorMessage = new { status = 400, message = "Failed to delete event." };
                return BadRequest(errorMessage);
            }
        }
    }
}
