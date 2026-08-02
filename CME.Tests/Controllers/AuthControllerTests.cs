using CME.Controllers;
using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace CME.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IUserService> _userServiceMock;
        private readonly Mock<IJwtService> _jwtServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _userServiceMock = new Mock<IUserService>();
            _jwtServiceMock = new Mock<IJwtService>();
            _controller = new AuthController(_userServiceMock.Object, _jwtServiceMock.Object);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithToken()
        {
            // Arrange
            var loginDto = new UserLoginDto { Email = "PravinTesting_20260802_test@example.com", Password = "PravinTesting_20260802_password123" };
            var mockUser = new User
            {
                Id = "PravinTesting_20260802_507f1f77bcf86cd799439011",
                Email = "PravinTesting_20260802_test@example.com",
                FirstName = "PravinTesting_20260802_John",
                LastName = "PravinTesting_20260802_Doe",
                UserRole = "Doctor",
                IsActive = true
            };

            _userServiceMock
                .Setup(s => s.CheckLogin(It.IsAny<UserLoginDto>()))
                .ReturnsAsync(mockUser);

            _jwtServiceMock
                .Setup(s => s.GenerateToken(It.IsAny<User>()))
                .ReturnsAsync("PravinTesting_20260802_fake-jwt-token");

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new UserLoginDto { Email = "PravinTesting_20260802_wrong@example.com", Password = "PravinTesting_20260802_bad" };

            _userServiceMock
                .Setup(s => s.CheckLogin(It.IsAny<UserLoginDto>()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Invalid email or password", unauthorizedResult.Value);
        }
    }
}
