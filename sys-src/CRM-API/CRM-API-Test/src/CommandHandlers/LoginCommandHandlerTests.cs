using System;
using System.Threading.Tasks;
using CRM_API.EntityFramework;
using Microsoft.Extensions.Configuration;
using Moq;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.Services;
using Xunit;

public class LoginCommandHandlerTests
{
    private readonly Mock<UserOrm> _userOrmMock;
    private readonly Mock<LoginService> _loginServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _userOrmMock = new Mock<UserOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _loginServiceMock = new Mock<LoginService>();
        _handler = new LoginCommandHandler(_userOrmMock.Object, _loginServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsSession()
    {
        // Arrange
        var command = new LoginCommand
        {
            EMailAddress = "test@example.com",
            Password = "password123"
        };
        var sessionId = Guid.NewGuid();
        var user = new User()
        {
            Id = Guid.NewGuid(),
            EMailAddress = command.EMailAddress,
            Password = command.Password
        };
        var loginSession = new LoginSession
        {
            UserId = user.Id,
            Id = sessionId,
            Role = User.Role.User
        };
        var users = new List<User> { user };

        _userOrmMock.Setup(u => u.GetByEmail(command.EMailAddress)).Returns(users);
        _loginServiceMock.Setup(ls => ls.Login(users, command.Password, sessionId)).Returns(loginSession);

        // Act
        var result = await _handler.Handle(command, sessionId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(sessionId, result.Id);
        _userOrmMock.Verify(u => u.GetByEmail(command.EMailAddress), Times.Once);
        _loginServiceMock.Verify(ls => ls.Login(users, command.Password, sessionId), Times.Once);
        _userOrmMock.Verify(u => u.CreateSession(result), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidCredentials_ThrowsException()
    {
        // Arrange
        var command = new LoginCommand
        {
            EMailAddress = "test@example.com",
            Password = "wrongpassword"
        };
        var sessionId = Guid.NewGuid();

        _userOrmMock.Setup(u => u.GetByEmail(command.EMailAddress)).Returns<List<User>>(null); // Simulate user not found
        _loginServiceMock.Setup(ls => ls.Login(It.IsAny<List<User>>(), It.IsAny<string>(), It.IsAny<Guid>())).Throws(new Exception("Login failed"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, sessionId));
        _userOrmMock.Verify(u => u.GetByEmail(command.EMailAddress), Times.Once);
        _loginServiceMock.Verify(ls => ls.Login(It.IsAny<List<User>>(), It.IsAny<string>(), It.IsAny<Guid>()), Times.Once);
        _userOrmMock.Verify(u => u.CreateSession(It.IsAny<LoginSession>()), Times.Never);
    }
}
