using CME.Controllers;
using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using Xunit;

namespace CME.Tests.Controllers
{
    public class CMEControllerTests
    {
        private readonly Mock<ICMEService> _cmeServiceMock;
        private readonly Mock<IWhatsAppNotificationService> _whatsAppMock;
        private readonly CMEController _controller;

        public CMEControllerTests()
        {
            _cmeServiceMock = new Mock<ICMEService>();
            _whatsAppMock = new Mock<IWhatsAppNotificationService>();
            _controller = new CMEController(_cmeServiceMock.Object, _whatsAppMock.Object);
        }

        [Fact]
        public void GetAllCME_ReturnsOkWithList()
        {
            // Arrange
            var cmeList = new List<CMEModel>
            {
                new CMEModel { CMEId = "PravinTesting_20260802_CME_001", Title = "PravinTesting_20260802_Cardiology Update" }
            };

            _cmeServiceMock
                .Setup(s => s.GetAllCME(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int?>(), It.IsAny<int?>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(cmeList);

            // Act
            var result = _controller.GetAllCME();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedList = Assert.IsAssignableFrom<IEnumerable<CMEModel>>(okResult.Value);
            Assert.NotEmpty(returnedList);
        }

        [Fact]
        public void AddEvent_NullPayload_ReturnsBadRequest()
        {
            // Act
            var result = _controller.AddEvent(null!);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void AddEvent_ValidPayload_ReturnsOk()
        {
            // Arrange
            var cme = new CMEModel { CMEId = "PravinTesting_20260802_CME_100", Title = "PravinTesting_20260802_Neurology Summit" };
            _cmeServiceMock.Setup(s => s.AddCME(cme)).Returns(true);

            // Act
            var result = _controller.AddEvent(cme);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public void DeleteCME_EmptyId_ReturnsBadRequest()
        {
            // Act
            var result = _controller.DeleteCME("");

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void DeleteCME_ValidId_ReturnsOk()
        {
            // Arrange
            string titleOut = "PravinTesting_20260802_Cardiology Summit";
            _cmeServiceMock
                .Setup(s => s.DeleteCME("PravinTesting_20260802_CME_001", out titleOut))
                .Returns(true);

            // Act
            var result = _controller.DeleteCME("PravinTesting_20260802_CME_001");

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }
    }
}
