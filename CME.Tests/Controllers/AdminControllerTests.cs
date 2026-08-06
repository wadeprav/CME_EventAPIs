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

        // ======================================================
        // 1. DASHBOARD & USERS CRUD TESTS
        // ======================================================
        [Fact]
        public async Task GetDashboardSummary_ReturnsOkWithMetrics()
        {
            var mockSummary = new AdminDashboardSummaryDto { TotalUsers = 10, ActiveUsers = 8 };
            _adminServiceMock.Setup(s => s.GetDashboardSummaryAsync()).ReturnsAsync(mockSummary);

            var result = await _controller.GetDashboardSummary();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task CreateUser_ValidDto_ReturnsOk()
        {
            var dto = new AdminCreateUserDto
            {
                Email = "PravinTesting_20260806_admin_created@cme.com",
                Password = "PravinTesting_20260806_Password123!",
                FirstName = "PravinTesting_20260806_AdminUser"
            };
            var createdUser = new User { Id = "PravinTesting_20260806_id1", Email = dto.Email };

            _adminServiceMock.Setup(s => s.CreateUserAsync(dto)).ReturnsAsync(createdUser);

            var result = await _controller.CreateUser(dto);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetUserById_ValidId_ReturnsOk()
        {
            var user = new User { Id = "PravinTesting_20260806_id1", Email = "PravinTesting_20260806_user@cme.com" };
            _adminServiceMock.Setup(s => s.GetUserByIdAsync("PravinTesting_20260806_id1")).ReturnsAsync(user);

            var result = await _controller.GetUserById("PravinTesting_20260806_id1");
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task UpdateUser_ValidUserId_ReturnsOk()
        {
            var dto = new AdminUpdateUserDto { Id = "PravinTesting_20260806_id1", FirstName = "UpdatedName" };
            _adminServiceMock.Setup(s => s.UpdateUserAsync("PravinTesting_20260806_id1", dto)).ReturnsAsync(true);

            var result = await _controller.UpdateUser("PravinTesting_20260806_id1", dto);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task DeleteUser_ValidUserId_ReturnsOk()
        {
            _adminServiceMock.Setup(s => s.DeleteUserAsync("PravinTesting_20260806_id1", "admin@cme.com")).ReturnsAsync(true);

            var result = await _controller.DeleteUser("PravinTesting_20260806_id1", "admin@cme.com");
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        // ======================================================
        // 2. CME EVENT CRUD TESTS
        // ======================================================
        [Fact]
        public async Task CreateCME_ValidPayload_ReturnsOk()
        {
            var cme = new CMEModel { CMEId = "PravinTesting_20260806_CME_1", Title = "PravinTesting_20260806_Title" };
            _adminServiceMock.Setup(s => s.CreateCMEAsync(cme, "admin@cme.com")).ReturnsAsync(cme);

            var result = await _controller.CreateCME(cme, "admin@cme.com");
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetCMEById_ValidCMEId_ReturnsOk()
        {
            var cme = new CMEModel { CMEId = "PravinTesting_20260806_CME_1", Title = "PravinTesting_20260806_Title" };
            _adminServiceMock.Setup(s => s.GetCMEByIdAsync("PravinTesting_20260806_CME_1")).ReturnsAsync(cme);

            var result = await _controller.GetCMEById("PravinTesting_20260806_CME_1");
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task UpdateCME_ValidCMEId_ReturnsOk()
        {
            var dto = new CMEUpdateDTO { Title = "Updated Title" };
            _adminServiceMock.Setup(s => s.UpdateCMEAsync("PravinTesting_20260806_CME_1", dto, "admin@cme.com")).ReturnsAsync(true);

            var result = await _controller.UpdateCME("PravinTesting_20260806_CME_1", dto, "admin@cme.com");
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task DeleteCME_ValidCMEId_ReturnsOk()
        {
            _adminServiceMock.Setup(s => s.DeleteCMEAsync("PravinTesting_20260806_CME_1", "admin@cme.com")).ReturnsAsync(true);

            var result = await _controller.DeleteCME("PravinTesting_20260806_CME_1", "admin@cme.com");
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        // ======================================================
        // 3. REGISTRATION CRUD TESTS
        // ======================================================
        [Fact]
        public async Task CreateRegistration_ValidDto_ReturnsOk()
        {
            var dto = new AdminCreateRegistrationDto
            {
                CMEId = "PravinTesting_20260806_CME_1",
                EmailId = "PravinTesting_20260806_user@cme.com"
            };
            var reg = new CMERegistrationByUser { Id = "PravinTesting_20260806_reg1", CMEId = dto.CMEId, EmailId = dto.EmailId };

            _adminServiceMock.Setup(s => s.CreateRegistrationAsync(dto)).ReturnsAsync(reg);

            var result = await _controller.CreateRegistration(dto);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetRegistrationById_ValidId_ReturnsOk()
        {
            var reg = new CMERegistrationByUser { Id = "PravinTesting_20260806_reg1", CMEId = "CME1" };
            _adminServiceMock.Setup(s => s.GetRegistrationByIdAsync("PravinTesting_20260806_reg1")).ReturnsAsync(reg);

            var result = await _controller.GetRegistrationById("PravinTesting_20260806_reg1");
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task UpdateRegistration_ValidId_ReturnsOk()
        {
            var dto = new AdminUpdateRegistrationDto { RegistrationId = "PravinTesting_20260806_reg1", IsCMEAttended = true };
            _adminServiceMock.Setup(s => s.UpdateRegistrationAsync("PravinTesting_20260806_reg1", dto)).ReturnsAsync(true);

            var result = await _controller.UpdateRegistration("PravinTesting_20260806_reg1", dto);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task DeleteRegistration_ValidId_ReturnsOk()
        {
            _adminServiceMock.Setup(s => s.DeleteRegistrationAsync("PravinTesting_20260806_reg1", "admin@cme.com")).ReturnsAsync(true);

            var result = await _controller.DeleteRegistration("PravinTesting_20260806_reg1", "admin@cme.com");
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        // ======================================================
        // 4. LOGS MANAGEMENT TESTS
        // ======================================================
        [Fact]
        public async Task GetLogFiles_ReturnsOkWithList()
        {
            var logs = new List<string> { "app_2026-08-06.txt", "application_detailed_2026-08-06.txt" };
            _adminServiceMock.Setup(s => s.GetLogFilesAsync()).ReturnsAsync(logs);

            var result = await _controller.GetLogFiles();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task ReadLogFile_ValidFileName_ReturnsContent()
        {
            _adminServiceMock.Setup(s => s.ReadLogFileAsync("app_2026-08-06.txt")).ReturnsAsync("LOG_FILE_CONTENT_TEST");

            var result = await _controller.ReadLogFile("app_2026-08-06.txt");
            var contentResult = Assert.IsType<ContentResult>(result);
            Assert.Equal("LOG_FILE_CONTENT_TEST", contentResult.Content);
        }
    }
}
