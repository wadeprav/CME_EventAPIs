using CME.Controllers;
using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace CME.Tests.Controllers
{
    public class AdminControllerTests
    {
        private readonly Mock<IAdminService> _adminServiceMock;
        private readonly AdminController _controller;

        public AdminControllerTests()
        {
            _adminServiceMock = new Mock<IAdminService>();
            _controller = new AdminController(_adminServiceMock.Object);
        }

        [Fact]
        public async Task GetDashboardSummary_ReturnsOkWithMetrics()
        {
            // Arrange
            var mockSummary = new AdminDashboardSummaryDto
            {
                TotalUsers = 10,
                ActiveUsers = 8,
                PendingUsers = 2,
                TotalDoctors = 7,
                TotalOrganizers = 2,
                TotalAdmins = 1,
                TotalCMEs = 5,
                ActiveCMEs = 4,
                TotalRegistrations = 12,
                TotalCreditsIssued = 36
            };

            _adminServiceMock.Setup(s => s.GetDashboardSummaryAsync()).ReturnsAsync(mockSummary);

            // Act
            var result = await _controller.GetDashboardSummary();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetPendingUsers_ReturnsOkWithList()
        {
            // Arrange
            var pendingList = new List<User>
            {
                new User { Id = "PravinTesting_20260802_pending_id_1", Email = "PravinTesting_20260802_pending@cme.com", IsActive = false }
            };

            _adminServiceMock.Setup(s => s.GetPendingUsersAsync()).ReturnsAsync(pendingList);

            // Act
            var result = await _controller.GetPendingUsers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task ActivateUser_ValidUserId_ReturnsOk()
        {
            // Arrange
            _adminServiceMock.Setup(s => s.ActivateUserAsync("PravinTesting_20260802_user_id_1", "PravinTesting_20260802_admin@cme.com")).ReturnsAsync(true);

            // Act
            var result = await _controller.ActivateUser("PravinTesting_20260802_user_id_1", "PravinTesting_20260802_admin@cme.com");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task ActivateUser_UserNotFound_ReturnsNotFound()
        {
            // Arrange
            _adminServiceMock.Setup(s => s.ActivateUserAsync("PravinTesting_20260802_invalid_id", null)).ReturnsAsync(false);

            // Act
            var result = await _controller.ActivateUser("PravinTesting_20260802_invalid_id", null);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUserRole_ValidPayload_ReturnsOk()
        {
            // Arrange
            var dto = new UpdateUserRoleDto
            {
                UserId = "PravinTesting_20260802_user_id_1",
                NewRole = "Admin",
                UpdatedBy = "PravinTesting_20260802_superadmin@cme.com"
            };

            _adminServiceMock.Setup(s => s.UpdateUserRoleAsync(dto.UserId, dto.NewRole, dto.UpdatedBy)).ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateUserRole(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task ToggleCMEStatus_ValidCME_ReturnsOk()
        {
            // Arrange
            var dto = new ToggleCMEStatusDto
            {
                CMEId = "PravinTesting_20260802_CME_123",
                IsActive = true,
                UpdatedBy = "PravinTesting_20260802_admin@cme.com"
            };

            _adminServiceMock.Setup(s => s.ToggleCMEStatusAsync(dto.CMEId, dto.IsActive, dto.UpdatedBy)).ReturnsAsync(true);

            // Act
            var result = await _controller.ToggleCMEStatus(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}
