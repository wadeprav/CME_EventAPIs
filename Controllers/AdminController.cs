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
        // 2. GET PENDING USERS FOR APPROVAL
        // ======================================================
        [HttpGet("users/pending")]
        public async Task<ActionResult<IEnumerable<User>>> GetPendingUsers()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/users/pending called.");
            var users = await _adminService.GetPendingUsersAsync();
            return Ok(new
            {
                status = 200,
                message = "Pending users list retrieved successfully.",
                count = (users as List<User>)?.Count ?? 0,
                data = users
            });
        }

        // ======================================================
        // 3. GET USERS BY ROLE (Doctor / Organizer / Admin)
        // ======================================================
        [HttpGet("users/role")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsersByRole([FromQuery] string role = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] GET /api/Admin/users/role called for Role: '{role}'.");
            var users = await _adminService.GetUsersByRoleAsync(role);
            return Ok(new
            {
                status = 200,
                message = $"Users for role '{role ?? "All"}' retrieved successfully.",
                data = users
            });
        }

        // ======================================================
        // 4. ACTIVATE USER ACCOUNT
        // ======================================================
        [HttpPut("users/{userId}/activate")]
        [HttpPost("users/{userId}/activate")]
        public async Task<IActionResult> ActivateUser(string userId, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Activating User ID: '{userId}'.");
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest(new { status = 400, message = "User ID is required." });

            var success = await _adminService.ActivateUserAsync(userId, adminEmail);
            if (!success)
                return NotFound(new { status = 404, message = $"User with ID '{userId}' not found." });

            return Ok(new
            {
                status = 200,
                message = $"User account '{userId}' activated successfully."
            });
        }

        // ======================================================
        // 5. DEACTIVATE USER ACCOUNT
        // ======================================================
        [HttpPut("users/{userId}/deactivate")]
        [HttpPost("users/{userId}/deactivate")]
        public async Task<IActionResult> DeactivateUser(string userId, [FromQuery] string adminEmail = null)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Deactivating User ID: '{userId}'.");
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest(new { status = 400, message = "User ID is required." });

            var success = await _adminService.DeactivateUserAsync(userId, adminEmail);
            if (!success)
                return NotFound(new { status = 404, message = $"User with ID '{userId}' not found." });

            return Ok(new
            {
                status = 200,
                message = $"User account '{userId}' deactivated successfully."
            });
        }

        // ======================================================
        // 6. UPDATE USER ROLE
        // ======================================================
        [HttpPut("users/role/update")]
        [HttpPost("users/role/update")]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Updating User ID '{dto?.UserId}' role to '{dto?.NewRole}'.");
            if (!ModelState.IsValid || dto == null)
                return BadRequest(new { status = 400, message = "Invalid role update payload.", errors = ModelState });

            var success = await _adminService.UpdateUserRoleAsync(dto.UserId, dto.NewRole, dto.UpdatedBy);
            if (!success)
                return NotFound(new { status = 404, message = $"User with ID '{dto.UserId}' not found." });

            return Ok(new
            {
                status = 200,
                message = $"User ID '{dto.UserId}' role updated to '{dto.NewRole}' successfully."
            });
        }

        // ======================================================
        // 7. GET ALL CMEs FOR ADMIN REVIEW
        // ======================================================
        [HttpGet("cme/all")]
        public async Task<ActionResult<IEnumerable<CMEModel>>> GetAllCMEsForAdmin()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/cme/all called.");
            var cmes = await _adminService.GetAllCMEsForAdminAsync();
            return Ok(new
            {
                status = 200,
                message = "All CMEs retrieved successfully for Admin review.",
                data = cmes
            });
        }

        // ======================================================
        // 8. TOGGLE CME ACTIVE STATUS
        // ======================================================
        [HttpPut("cme/status/toggle")]
        [HttpPost("cme/status/toggle")]
        public async Task<IActionResult> ToggleCMEStatus([FromBody] ToggleCMEStatusDto dto)
        {
            _logger?.LogInformation($"[ADMIN CONTROLLER] Setting active status for CME ID '{dto?.CMEId}' to '{dto?.IsActive}'.");
            if (!ModelState.IsValid || dto == null)
                return BadRequest(new { status = 400, message = "Invalid status toggle payload.", errors = ModelState });

            var success = await _adminService.ToggleCMEStatusAsync(dto.CMEId, dto.IsActive, dto.UpdatedBy);
            if (!success)
                return NotFound(new { status = 404, message = $"CME Event with ID '{dto.CMEId}' not found." });

            return Ok(new
            {
                status = 200,
                message = $"CME Event '{dto.CMEId}' active status set to '{dto.IsActive}' successfully."
            });
        }

        // ======================================================
        // 9. GET ALL REGISTRATIONS FOR PLATFORM OVERSIGHT
        // ======================================================
        [HttpGet("registrations/all")]
        public async Task<ActionResult<IEnumerable<CMERegistrationByUser>>> GetAllRegistrations()
        {
            _logger?.LogInformation("[ADMIN CONTROLLER] GET /api/Admin/registrations/all called.");
            var registrations = await _adminService.GetAllRegistrationsAsync();
            return Ok(new
            {
                status = 200,
                message = "All CME registrations retrieved successfully.",
                data = registrations
            });
        }
    }
}
