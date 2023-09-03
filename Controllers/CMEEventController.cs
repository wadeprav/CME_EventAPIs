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
    public class CMEEventController : ControllerBase
    {
        private readonly ICMEEventRepository _repository;

        public CMEEventController(ICMEEventRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        //[HttpGet]
        //public ActionResult<IEnumerable<CMEEvent>> GetAllEvents()
        //{
        //    var events = _repository.GetAllEvents();
        //    return Ok(events);
        //}
        [HttpGet]
        public ActionResult<IEnumerable<CMEEvent>> GetAllEvents([FromQuery] string location = null)
        {
            IEnumerable<CMEEvent> events;

            if (string.IsNullOrEmpty(location))
            {
                // If no location parameter is provided, return all CME events
                events = _repository.GetAllEvents();
            }
            else
            {
                // If a location parameter is provided, filter events by location
                events = _repository.GetAllEvents().Where(e => e.Location == location);
            }

            return Ok(events);
        }
        [HttpGet("{id}")]
        public ActionResult<CMEEvent> GetEventById(int id)
        {
            var cmeEvent = _repository.GetEventById(id);
            if (cmeEvent == null)
            {
                return NotFound();
            }
            return Ok(cmeEvent);
        }

        [HttpPost]
        public IActionResult AddEvent([FromBody] CMEEvent cmeEvent)
        {
            if (cmeEvent == null)
            {
                return BadRequest();
            }

            _repository.AddEvent(cmeEvent);

            return CreatedAtAction(nameof(GetEventById), new { id = cmeEvent.CMEId }, cmeEvent);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEvent(int id, [FromBody] CMEEvent cmeEvent)
        {
            if (cmeEvent == null || id != cmeEvent.CMEId)
            {
                return BadRequest();
            }

            var existingEvent = _repository.GetEventById(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            _repository.UpdateEvent(id, cmeEvent);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEvent(int id)
        {
            var existingEvent = _repository.GetEventById(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            _repository.DeleteEvent(id);

            return NoContent();
        }
    }
}
