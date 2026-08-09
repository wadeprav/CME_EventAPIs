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
    public class CMERegistrationControllerTests
    {
        private readonly Mock<ICMERegistrationService> _serviceMock;
        private readonly CMERegistrationController _controller;

        public CMERegistrationControllerTests()
        {
            _serviceMock = new Mock<ICMERegistrationService>();
            _controller = new CMERegistrationController(_serviceMock.Object);
        }

        [Fact]
        public async Task RegisterForCME_ValidPayload_ReturnsOk()
        {
            // Arrange
            var registration = new CMERegistrationByUser
            {
                CMEId = "PravinTesting_20260802_CME_001",
                EmailId = "PravinTesting_20260802_doctor@example.com"
            };

            _serviceMock
                .Setup(s => s.RegisterUserForCME(It.IsAny<CMERegistrationByUser>()))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.RegisterForCME(registration);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetByUser_ReturnsOkWithData()
        {
            // Arrange
            var registrations = new List<CMERegistrationByUser>
            {
                new CMERegistrationByUser { CMEId = "PravinTesting_20260802_CME_001", EmailId = "PravinTesting_20260802_doctor@example.com" }
            };

            _serviceMock
                .Setup(s => s.GetCMERegistrationByUserByCME(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(registrations);

            // Act
            var result = await _controller.GetByUser("PravinTesting_20260802_doctor@example.com", "PravinTesting_20260802_CME_001");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetByUser_NoRecords_ReturnsOkWithMessage()
        {
            // Arrange
            _serviceMock
                .Setup(s => s.GetCMERegistrationByUserByCME(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<CMERegistrationByUser>());

            // Act
            var result = await _controller.GetByUser("nonexistent@example.com", "NO_CME_001");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task UpdateStatus_ValidDto_ReturnsOk()
        {
            // Arrange
            var dto = new UpdateCMEStatusDto
            {
                CMEId = "PravinTesting_20260802_CME_001",
                EmailId = "PravinTesting_20260802_doctor@example.com",
                PaymentStatus = PaymentStatus.Confirmed,
                IsCMEAttended = true
            };

            var updatedReg = new CMERegistrationByUser
            {
                CMEId = "PravinTesting_20260802_CME_001",
                EmailId = "PravinTesting_20260802_doctor@example.com",
                IsCMEAttended = true
            };

            _serviceMock
                .Setup(s => s.UpdateStatusAndAttendance(It.IsAny<UpdateCMEStatusDto>()))
                .ReturnsAsync(updatedReg);

            // Act
            var result = await _controller.UpdateStatus(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}
