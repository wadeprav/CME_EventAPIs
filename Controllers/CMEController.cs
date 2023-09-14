using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using CME.Model;
using CME.Interfaces;
using System.Linq;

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

        [HttpPost]
        public IActionResult AddEvent([FromBody] Model.CMEModel cmeEvent)
        {
            if (cmeEvent == null)
            {
                return BadRequest();
            }

            _repository.AddCME(cmeEvent);

            return CreatedAtAction(nameof(GetEventById), new { id = cmeEvent.CMEId }, cmeEvent);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEvent(string id, [FromBody] Model.CMEModel cmeEvent)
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

            _repository.UpdateCME(id, cmeEvent);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEvent(string id)
        {
            var existingEvent = _repository.GetCMEByCmeId(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            _repository.DeleteCME(id);

            return NoContent();
        }
    }
}
