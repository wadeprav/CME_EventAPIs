using CME.Model;
using CME.Interface;
using CME.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuMasterController : ControllerBase
    {
        private readonly IMenuService _MenuService;

        public MenuMasterController(IMenuService EnquiryService)
        {
            _MenuService = EnquiryService;
        }
        [HttpGet("GetAllMenu")]
        public async Task<ActionResult<IEnumerable<MenuMasterModel>>> GetAll()
        {
            var users = await _MenuService.GetAllMenusOrderedBySequence();
            return Ok(users);
        }
        [HttpPost("CreateMenu")]
        public async Task<IActionResult> Create(MenuMasterModel Report)
        {
            try
            {
                await _MenuService.Create(Report);
                return Ok(Report);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(string id)
        {
            try
            {
                var result = await _MenuService.DeleteById(id);

                if (!result)
                    return NotFound();

                return NoContent(); // 204 No Content
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
