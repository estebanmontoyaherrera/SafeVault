using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using SafeVault.API.Controllers;
using SafeVault.API.Services;
using SafeVault.API.Models;
using SafeVault.API.DTOs;
using FluentAssertions;

namespace SafeVault.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<AuthService> _authServiceMock;
        private readonly Mock<TokenService> _tokenServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<AuthService>();
            _tokenServiceMock = new Mock<TokenService>();

            _controller = new AuthController(
                _authServiceMock.Object,
                _tokenServiceMock.Object
            );
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenUserIsNull()
        {
            // Arrange
            var request = new AuthRequest
            {
                Email = "test@test.com",
                Password = "123"
            };

            _authServiceMock
                .Setup(x => x.Login(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync((User)null);

            // Act
            var result = await _controller.Login(request);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public async Task Login_ReturnsToken_WhenUserIsValid()
        {
            // Arrange
            var request = new AuthRequest
            {
                Email = "test@test.com",
                Password = "123"
            };

            var user = new User
            {
                Email = "test@test.com",
                Role = "User"
            };

            _authServiceMock
                .Setup(x => x.Login(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(user);

            _tokenServiceMock
                .Setup(x => x.GenerateToken(It.IsAny<User>()))
                .Returns("fake-jwt-token");

            // Act
            var result = await _controller.Login(request);

            // Assert
            var okResult = result as OkObjectResult;

            okResult.Should().NotBeNull();
            okResult.Value.Should().NotBeNull();
        }
    }
}