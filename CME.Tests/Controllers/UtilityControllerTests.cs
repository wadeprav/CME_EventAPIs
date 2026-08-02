using CME.Controllers;
using CME.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace CME.Tests.Controllers
{
    public class UtilityControllerTests
    {
        private readonly Mock<IWhatsAppNotificationService> _whatsAppMock;
        private readonly UtilityController _controller;

        public UtilityControllerTests()
        {
            _whatsAppMock = new Mock<IWhatsAppNotificationService>();
            _controller = new UtilityController(_whatsAppMock.Object);
        }

        [Fact]
        public async Task ShareMessageToWhatsapp_ReturnsOk()
        {
            // Arrange
            _whatsAppMock
                .Setup(s => s.SendMessageAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync("PravinTesting_20260802_fake-sid-123");

            // Act
            var result = await _controller.ShareMessageToWhatsapp("+919999999999", "PravinTesting_20260802_Test Message");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}
