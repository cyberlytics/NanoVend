using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CRM_API.EntityFramework;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.Commands;
using NV_CRM_Service.Services;
using Xunit;
using Moq;
using Microsoft.Extensions.Configuration;
using NV_CRM_Service.CommandHandlers;

namespace NV_CRM_Service.Tests.CommandHandlers
{
    public class LoginCommandHandlerTests
    {
        private readonly Mock<UserORM> _mockUserORM;
        private readonly Mock<LoginService> _mockLoginService;
        private readonly LoginCommandHandler _handler;

        public LoginCommandHandlerTests()
        {
            // Create mocks
            _mockUserORM = new Mock<UserORM>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
            _mockLoginService = new Mock<LoginService>();

            // Create the handler
            _handler = new LoginCommandHandler();

            // Use reflection to inject mocked dependencies
            var handlerType = typeof(LoginCommandHandler);
            handlerType.GetField("_userORM", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(_handler, _mockUserORM.Object);
            handlerType.GetField("_loginService", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(_handler, _mockLoginService.Object);
        }

        [Fact]
        public async Task Handle_ValidCredentials_ReturnsLoginSession()
        {
            // Arrange
            var command = new LoginCommand { EMailAddress = "test@example.in", Password = "password" };
            var sessionId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var users = new List<User> { new User(){EMailAddress = "test@example.in", Password = "password", Id = userId} };
            var expectedSession = new LoginSession(){UserId = userId, Role = User.Role.User, Id = sessionId};

            _mockUserORM.Setup(u => u.GetByEmail(command.EMailAddress)).Returns(users);
            _mockLoginService.Setup(l => l.login(users, command.Password, sessionId)).Returns(expectedSession);

            // Act
            var result = await _handler.handle(command, sessionId);
            
            // Assert
            Assert.Equal(expectedSession, result);
            _mockUserORM.Verify(u => u.GetByEmail(command.EMailAddress), Times.Once);
            _mockUserORM.Verify(u => u.CreateSession(expectedSession), Times.Once);
        }

        [Fact]
        public async Task Handle_InvalidCredentials_ThrowsException()
        {
            // Arrange
            var command = new LoginCommand { EMailAddress = "test@example.in", Password = "wrong_password" };
            var sessionId = Guid.NewGuid();
            var users = new List<User> { new User() };

            _mockUserORM.Setup(u => u.GetByEmail(command.EMailAddress)).Returns(users);
            _mockLoginService.Setup(l => l.login(users, command.Password, sessionId)).Throws<Exception>();

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _handler.handle(command, sessionId));
            _mockUserORM.Verify(u => u.CreateSession(It.IsAny<LoginSession>()), Times.Never);
        }

        [Fact]
        public async Task Handle_UserNotFound_ThrowsException()
        {
            // Arrange
            var command = new LoginCommand { EMailAddress = "nonexistent@example.com", Password = "password" };
            var sessionId = Guid.NewGuid();

            _mockUserORM.Setup(u => u.GetByEmail(command.EMailAddress)).Returns(new List<User>());
            _mockLoginService.Setup(l => l.login(It.IsAny<List<User>>(), It.IsAny<string>(), It.IsAny<Guid>()))
                .Throws(new Exception("login should not be called when no users are found"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _handler.handle(command, sessionId));
            _mockLoginService.Verify(l => l.login(It.IsAny<List<User>>(), It.IsAny<string>(), It.IsAny<Guid>()), Times.Once);
            _mockUserORM.Verify(u => u.CreateSession(It.IsAny<LoginSession>()), Times.Never);
        }
    }
}