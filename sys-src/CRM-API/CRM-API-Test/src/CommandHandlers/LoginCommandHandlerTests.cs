using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;
using CRM_API.Services;
using Microsoft.Extensions.Configuration;
using Moq;

namespace CRM_API_Test.CommandHandlers;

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
        var command = new LoginCommand(new GetLoginDto("test@example.com", "password123"));
        var sessionId = Guid.NewGuid();
        var user = new User(Guid.NewGuid(), "John", "Doe", "test@example.com", "password123", "1234567890");
        var loginSession = new LoginSession
        {
            UserId = user.Id,
            Id = sessionId,
            Role = User.Role.User
        };
        var users = new List<User> { user };

        _userOrmMock.Setup(u => u.GetByEmail(command.EMailAddress)).ReturnsAsync(users);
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
        var command = new LoginCommand(new GetLoginDto("test@example.com", "wrongpassword"));
        var sessionId = Guid.NewGuid();
        var users = new List<User>();

        _userOrmMock.Setup(u => u.GetByEmail(command.EMailAddress)).ReturnsAsync(users); // Simulate user not found
        _loginServiceMock.Setup(ls => ls.Login(It.IsAny<List<User>>(), It.IsAny<string>(), It.IsAny<Guid>())).Throws(new Exception("Login failed"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, sessionId));
        _userOrmMock.Verify(u => u.GetByEmail(command.EMailAddress), Times.Once);
        _loginServiceMock.Verify(ls => ls.Login(It.IsAny<List<User>>(), It.IsAny<string>(), It.IsAny<Guid>()), Times.Once);
        _userOrmMock.Verify(u => u.CreateSession(It.IsAny<LoginSession>()), Times.Never);
    }
}