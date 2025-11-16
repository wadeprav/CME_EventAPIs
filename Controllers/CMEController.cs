using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using CME.Model;
using CME.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using CME.Utilities;
using Microsoft.AspNetCore.Authorization;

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
            try
            {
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
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("admin/cme/{cmeId}/update")]
        public IActionResult UpdateEvent(string cmeId, [FromBody] CMEUpdateDTO cmeUpdate)
        {
            if (cmeUpdate == null)
            {
                return BadRequest();
            }

            bool updateResult = _repository.UpdateCME(cmeId, cmeUpdate);

            if (updateResult)
            {
                // The update was successful
                var successMessage = new { status = 200, message = "CME Event updated successfully." };
                return Ok(successMessage);
            }
            else
            {
                // The update failed
                var errorMessage = new { status = 400, message = "Failed to update the CME Event." };
                return BadRequest(errorMessage);
            }
        }
    }
}
