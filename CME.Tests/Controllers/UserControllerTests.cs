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
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _userServiceMock;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new UserController(_userServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Id = "PravinTesting_20260802_507f1f77bcf86cd799439011", Email = "PravinTesting_20260802_user1@example.com" }
            };

            _userServiceMock.Setup(s => s.GetAll()).ReturnsAsync(users);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<User>>(okResult.Value);
            Assert.NotEmpty(list);
        }

        [Fact]
        public async Task GetUser_NoIdOrEmail_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetUser(null, null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ValidUser_ReturnsOk()
        {
            // Arrange
            var user = new User { Email = "PravinTesting_20260802_newuser@example.com" };

            _userServiceMock.Setup(s => s.Create(user)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Create(user);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task Delete_UserNotFound_ReturnsNotFound()
        {
            // Arrange
            _userServiceMock
                .Setup(s => s.GetUser("PravinTesting_20260802_nonexistentid", null))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.Delete("PravinTesting_20260802_nonexistentid");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ValidUser_ReturnsNoContent()
        {
            // Arrange
            var user = new User { Id = "PravinTesting_20260806_validid", Email = "valid@cme.com" };
            _userServiceMock.Setup(s => s.GetUser("PravinTesting_20260806_validid", null)).ReturnsAsync(user);
            _userServiceMock.Setup(s => s.Delete("PravinTesting_20260806_validid")).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete("PravinTesting_20260806_validid");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}
