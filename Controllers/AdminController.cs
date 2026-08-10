using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IAdminService adminService,
            ILogger<AdminController> logger = null)
        {
            _adminService = adminService ?? throw new ArgumentNullException(nameof(adminService));
            _logger = logger;
        }

        // ======================================================
        // 1. GET SYSTEM DASHBOARD SUMMARY
        // ======================================================
        [HttpGet("dashboard/summary")]
        public async Task<ActionResult<AdminDashboardSummaryDto>> GetDashboardSummary()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/dashboard/summary called.");
            var summary = await _adminService.GetDashboardSummaryAsync();
            return Ok(new
            {
                status = 200,
                message = "Admin dashboard summary retrieved successfully.",
                data = summary
            });
        }

        // ======================================================
        // 2. ADMIN USER CRUD ENDPOINTS
        // ======================================================
        [HttpPost("users/create")]
        public async Task<IActionResult> CreateUser([FromBody] AdminCreateUserDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin creating user for Email: '{dto?.Email}'.");
            if (!ModelState.IsValid || dto == null)
                return BadRequest(new { status = 400, message = "Invalid create user payload.", errors = ModelState });

            var user = await _adminService.CreateUserAsync(dto);
            return Ok(new
            {
                status = 201,
                message = $"User account '{user.Email}' created successfully by Admin.",
                data = user
            });
        }

        [HttpGet("users/{id}")]
        public async Task<ActionResult<User>> GetUserById(string id)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Querying user ID: '{id}'.");
            var user = await _adminService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { status = 404, message = $"User with ID '{id}' not found." });

            return Ok(new { status = 200, data = user });
        }

        [HttpGet("users/all")]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers([FromQuery] string role = null, [FromQuery] bool? isActive = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] GET /api/Admin/users/all called. Role: '{role}', IsActive: '{isActive}'.");
            var users = await _adminService.GetAllUsersAsync(role, isActive);
            return Ok(new { status = 200, count = (users as List<User>)?.Count ?? 0, data = users });
        }

        [HttpPut("users/{userId}/update")]
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] AdminUpdateUserDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin updating user ID: '{userId}'.");
            if (dto == null) return BadRequest(new { status = 400, message = "Update payload required." });

            var success = await _adminService.UpdateUserAsync(userId, dto);
            if (!success)
                return NotFound(new { status = 404, message = $"User with ID '{userId}' not found." });

            return Ok(new { status = 200, message = $"User account '{userId}' updated successfully by Admin." });
        }

        [HttpDelete("users/{userId}/delete")]
        public async Task<IActionResult> DeleteUser(string userId, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin deleting user ID: '{userId}'.");
            var success = await _adminService.DeleteUserAsync(userId, adminEmail);
            if (!success)
                return NotFound(new { status = 404, message = $"User with ID '{userId}' not found." });

            return Ok(new { status = 200, message = $"User account '{userId}' deleted successfully by Admin." });
        }

        [HttpGet("users/pending")]
        public async Task<ActionResult<IEnumerable<User>>> GetPendingUsers()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/users/pending called.");
            var users = await _adminService.GetPendingUsersAsync();
            return Ok(new { status = 200, count = (users as List<User>)?.Count ?? 0, data = users });
        }

        [HttpPut("users/{userId}/activate")]
        [HttpPost("users/{userId}/activate")]
        public async Task<IActionResult> ActivateUser(string userId, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Activating User ID: '{userId}'.");
            var success = await _adminService.ActivateUserAsync(userId, adminEmail);
            if (!success) return NotFound(new { status = 404, message = $"User with ID '{userId}' not found." });
            return Ok(new { status = 200, message = $"User account '{userId}' activated successfully." });
        }

        [HttpPut("users/{userId}/deactivate")]
        [HttpPost("users/{userId}/deactivate")]
        public async Task<IActionResult> DeactivateUser(string userId, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Deactivating User ID: '{userId}'.");
            var success = await _adminService.DeactivateUserAsync(userId, adminEmail);
            if (!success) return NotFound(new { status = 404, message = $"User with ID '{userId}' not found." });
            return Ok(new { status = 200, message = $"User account '{userId}' deactivated successfully." });
        }

        [HttpPut("users/role/update")]
        [HttpPost("users/role/update")]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Updating User ID '{dto?.UserId}' role to '{dto?.NewRole}'.");
            if (!ModelState.IsValid || dto == null) return BadRequest(new { status = 400, message = "Invalid role update payload." });
            var success = await _adminService.UpdateUserRoleAsync(dto.UserId, dto.NewRole, dto.UpdatedBy);
            if (!success) return NotFound(new { status = 404, message = $"User with ID '{dto.UserId}' not found." });
            return Ok(new { status = 200, message = $"User ID '{dto.UserId}' role updated to '{dto.NewRole}' successfully." });
        }

        // ======================================================
        // 3. ADMIN CME EVENT CRUD ENDPOINTS
        // ======================================================
        [HttpPost("cme/create")]
        public async Task<IActionResult> CreateCME([FromBody] CMEModel cmeEvent, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin creating CME Event '{cmeEvent?.Title}'.");
            if (cmeEvent == null) return BadRequest(new { status = 400, message = "CME Event payload required." });

            var createdCme = await _adminService.CreateCMEAsync(cmeEvent, adminEmail);
            return Ok(new { status = 201, message = $"CME Event '{createdCme.CMEId}' created successfully by Admin.", data = createdCme });
        }

        [HttpGet("cme/{cmeId}")]
        public async Task<ActionResult<CMEModel>> GetCMEById(string cmeId)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Querying CME ID: '{cmeId}'.");
            var cme = await _adminService.GetCMEByIdAsync(cmeId);
            if (cme == null) return NotFound(new { status = 404, message = $"CME Event '{cmeId}' not found." });
            return Ok(new { status = 200, data = cme });
        }

        [HttpGet("cme/all")]
        public async Task<ActionResult<IEnumerable<CMEModel>>> GetAllCMEsForAdmin()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/cme/all called.");
            var cmes = await _adminService.GetAllCMEsForAdminAsync();
            return Ok(new { status = 200, data = cmes });
        }

        [HttpPut("cme/{cmeId}/update")]
        public async Task<IActionResult> UpdateCME(string cmeId, [FromBody] CMEUpdateDTO dto, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin updating CME Event ID: '{cmeId}'.");
            if (dto == null) return BadRequest(new { status = 400, message = "CME update payload required." });

            var success = await _adminService.UpdateCMEAsync(cmeId, dto, adminEmail);
            if (!success) return NotFound(new { status = 404, message = $"CME Event '{cmeId}' not found." });
            return Ok(new { status = 200, message = $"CME Event '{cmeId}' updated successfully by Admin." });
        }

        [HttpDelete("cme/{cmeId}/delete")]
        public async Task<IActionResult> DeleteCME(string cmeId, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin deleting CME Event ID: '{cmeId}'.");
            var success = await _adminService.DeleteCMEAsync(cmeId, adminEmail);
            if (!success) return NotFound(new { status = 404, message = $"CME Event '{cmeId}' not found." });
            return Ok(new { status = 200, message = $"CME Event '{cmeId}' deleted successfully by Admin." });
        }

        [HttpPut("cme/status/toggle")]
        [HttpPost("cme/status/toggle")]
        public async Task<IActionResult> ToggleCMEStatus([FromBody] ToggleCMEStatusDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Setting active status for CME ID '{dto?.CMEId}' to '{dto?.IsActive}'.");
            if (!ModelState.IsValid || dto == null) return BadRequest(new { status = 400, message = "Invalid status toggle payload." });
            var success = await _adminService.ToggleCMEStatusAsync(dto.CMEId, dto.IsActive, dto.UpdatedBy);
            if (!success) return NotFound(new { status = 404, message = $"CME Event with ID '{dto.CMEId}' not found." });
            return Ok(new { status = 200, message = $"CME Event '{dto.CMEId}' active status set to '{dto.IsActive}' successfully." });
        }

        // ======================================================
        // 4. ADMIN REGISTRATION CRUD ENDPOINTS
        // ======================================================
        [HttpPost("registrations/create")]
        public async Task<IActionResult> CreateRegistration([FromBody] AdminCreateRegistrationDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin creating registration for Email '{dto?.EmailId}', CMEId '{dto?.CMEId}'.");
            if (!ModelState.IsValid || dto == null) return BadRequest(new { status = 400, message = "Invalid registration payload." });

            var reg = await _adminService.CreateRegistrationAsync(dto);
            return Ok(new { status = 201, message = $"Registration '{reg.Id}' created successfully by Admin.", data = reg });
        }

        [HttpGet("registrations/{id}")]
        public async Task<ActionResult<CMERegistrationByUser>> GetRegistrationById(string id)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Querying registration ID: '{id}'.");
            var reg = await _adminService.GetRegistrationByIdAsync(id);
            if (reg == null) return NotFound(new { status = 404, message = $"Registration ID '{id}' not found." });
            return Ok(new { status = 200, data = reg });
        }

        [HttpGet("registrations/all")]
        public async Task<ActionResult<IEnumerable<CMERegistrationByUser>>> GetAllRegistrations()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/registrations/all called.");
            var registrations = await _adminService.GetAllRegistrationsAsync();
            return Ok(new { status = 200, data = registrations });
        }

        [HttpPut("registrations/{id}/update")]
        public async Task<IActionResult> UpdateRegistration(string id, [FromBody] AdminUpdateRegistrationDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin updating registration ID: '{id}'.");
            if (dto == null) return BadRequest(new { status = 400, message = "Update registration payload required." });

            try
            {
                var success = await _adminService.UpdateRegistrationAsync(id, dto);
                if (!success) return NotFound(new { status = 404, message = $"Registration ID '{id}' not found." });
                return Ok(new { status = 200, message = $"Registration '{id}' updated successfully by Admin." });
            }
            catch (InvalidOperationException invEx)
            {
                _logger?.LogWarning($"[ADMIN CONTROLLER] UpdateRegistration invalid operation: {invEx.Message}");
                return BadRequest(new { status = 400, message = invEx.Message, detail = invEx.Message });
            }
            catch (Exception ex)
            {
                _logger?.LogWarning($"[ADMIN CONTROLLER] UpdateRegistration exception: {ex.Message}");
                return BadRequest(new { status = 400, message = ex.Message, detail = ex.Message });
            }
        }

        [HttpDelete("registrations/{id}/delete")]
        public async Task<IActionResult> DeleteRegistration(string id, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Admin deleting registration ID: '{id}'.");
            var success = await _adminService.DeleteRegistrationAsync(id, adminEmail);
            if (!success) return NotFound(new { status = 404, message = $"Registration ID '{id}' not found." });
            return Ok(new { status = 200, message = $"Registration '{id}' deleted successfully by Admin." });
        }

        // ======================================================
        // 5. ADMIN LOGS & TROUBLESHOOTING ENDPOINTS
        // ======================================================
        [HttpGet("logs")]
        public async Task<ActionResult<IEnumerable<string>>> GetLogFiles()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/logs called.");
            var files = await _adminService.GetLogFilesAsync();
            return Ok(new { status = 200, message = "Available log files retrieved.", count = (files as List<string>)?.Count ?? 0, data = files });
        }

        [HttpGet("logs/read")]
        public async Task<IActionResult> ReadLogFile([FromQuery] string fileName)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] GET /api/Admin/logs/read called for file: '{fileName}'.");
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest(new { status = 400, message = "Log fileName parameter is required." });

            var content = await _adminService.ReadLogFileAsync(fileName);
            if (content == null)
                return NotFound(new { status = 404, message = $"Log file '{fileName}' not found or unreadable." });

            return Content(content, "text/plain");
        }
    }
}
