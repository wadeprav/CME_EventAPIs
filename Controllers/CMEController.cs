using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;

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

        //// ================= GET CME BY CME ID =================
        //[HttpGet("cme/{cmeId}")]
        //public ActionResult<CMEModel> GetEventById(string cmeId)
        //{
        //    var cmeEvent = _repository.GetCMEByCmeId(cmeId);

        //    if (cmeEvent == null)
        //        return NotFound(new { message = "CME event not found" });

        //    return Ok(cmeEvent);
        //}

        // ================= ADD CME (ADMIN) =================
        //[Authorize]
        [HttpPost("admin/cme/add")]
        public IActionResult AddEvent([FromBody] CMEModel cmeEvent)
        {
            if (cmeEvent == null)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = "Invalid CME payload."
                });
            }

            try
            {
                _repository.AddCME(cmeEvent);

                return Ok(new
                {
                    status = 201,
                    message = $"CME Event '{cmeEvent.Title}' (ID: {cmeEvent.CMEId}) added successfully.",
                    cmeId = cmeEvent.CMEId,
                    title = cmeEvent.Title
                });
            }
            catch (Exception ex)
            {
                // Duplicate CME → Conflict
                if (ex.Message.Contains("already exists"))
                {
                    return Conflict(new
                    {
                        status = 409,
                        message = $"CME Event '{cmeEvent.Title}' (ID: {cmeEvent.CMEId}) already exists.",
                        cmeId = cmeEvent.CMEId,
                        title = cmeEvent.Title
                    });
                }

                // Generic server error
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to add CME Event '{cmeEvent.Title}' (ID: {cmeEvent.CMEId}).\n{ex.Message}",
                    detail = ex.Message + ":" + ex.InnerException.Message,
                    cmeId = cmeEvent.CMEId,
                    title = cmeEvent.Title
                });
            }
        }

        // ================= UPDATE CME (ADMIN) =================
        [Authorize]
        [HttpPut("admin/cme/{cmeId}/update")]
        public IActionResult UpdateEvent(
            string cmeId,
            [FromBody] CMEUpdateDTO cmeUpdate)
        {
            if (cmeUpdate == null)
                return BadRequest("Invalid update payload");

            var updateResult = _repository.UpdateCME(cmeId, cmeUpdate);

            if (updateResult)
            {
                return Ok(new
                {
                    status = 200,
                    message = $"CME Event updated successfully for {cmeId}:."
                });
            }

            return BadRequest(new
            {
                status = 400,
                message = $"Failed to update the CME Event for {cmeId}"
            });
        }

        //[Authorize]
        [HttpDelete("admin/cme/{cmeId}/delete")]
        public IActionResult DeleteCME(string cmeId)
        {
            if (string.IsNullOrWhiteSpace(cmeId))
            {
                return BadRequest(new
                {
                    status = 400,
                    message = "CME ID is required for deletion."
                });
            }

            try
            {
                var deleted = _repository.DeleteCME(cmeId, out string title);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        status = 404,
                        message = $"CME Event with ID '{cmeId}' was not found."
                    });
                }

                return Ok(new
                {
                    status = 200,
                    message = $"CME Event '{title}' (ID: {cmeId}) deleted successfully.",
                    cmeId,
                    title
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = $"Failed to delete CME Event with ID '{cmeId}'.",
                    detail = ex.Message
                });
            }
        }
        //[HttpDelete("admin/cme/delete-all")]
        //public IActionResult DeleteAllCMEs()
        //{
        //    try
        //    {
        //        var deleted = _repository.DeleteAllCMEs(out long deletedCount);

        //        if (!deleted)
        //        {
        //            return NotFound(new
        //            {
        //                status = 404,
        //                message = "No CME events found to delete."
        //            });
        //        }

        //        return Ok(new
        //        {
        //            status = 200,
        //            message = $"All CME events deleted successfully.",
        //            deletedCount
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            status = 500,
        //            message = "Failed to delete all CME events.",
        //            detail = ex.Message
        //        });
        //    }
        //}

    }
}
