using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;
using CRM_API.Services;
using Microsoft.Extensions.Configuration;
using Moq;

namespace CRM_API_Test.CommandHandlers;

public class CreateUserCommandHandlerTests
{
    private readonly Mock<UserOrm> _userServiceMock;
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _userServiceMock = new Mock<UserOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new CreateUserCommandHandler(_userServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsGetUserDTO_WhenSuccessful()
    {
        // Arrange
        var command = new CreateUserCommand(Guid.NewGuid(),new CreateUserDto("John", "Doe", "test@example.com", "password", "1234567890")) ;
        var sessionId = Guid.NewGuid();
        var user = new User(Guid.NewGuid(), "John", "Doe", "test@example.com", "password", "1234567890");
        
        _userServiceMock.Setup(service => service.GetByEmail(command.Dto.EMailAddress)).ReturnsAsync(new List<User>());
        _userServiceMock.Setup(service => service.CreateUserOrm(command)).ReturnsAsync(user);
        _userServiceMock.Setup(service => service.CreateSession(user.Id, sessionId, user.UserRole)).ReturnsAsync(new LoginSession(){ UserId = user.Id, Role = user.UserRole, Id = sessionId});

        // Mock the static method EMailService.SendEmail
        var emailServiceMock = new Mock<EMailService>();
        emailServiceMock.Setup(service => service.SendEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));

        // Act
        var result = await _handler.Handle(command, sessionId);

        // Assert
        Assert.Equal(user.FirstName, result.FirstName);
        Assert.Equal(user.LastName, result.LastName);
    }

    [Fact]
    public async Task Handle_ThrowsArgumentException_WhenEmailAlreadyExists()
    {
        // Arrange
        var command = new CreateUserCommand(Guid.NewGuid(), new CreateUserDto("John", "Doe", "test@example.com", "password", "1234567890"));
        var sessionId = Guid.NewGuid();

        _userServiceMock.Setup(service => service.GetByEmail(command.Dto.EMailAddress)).ReturnsAsync(new List<User> { new User(Guid.NewGuid(), "John", "Doe", "test@example.com", "password", "12345678890") });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(command, sessionId));
        Assert.Equal("The Email test@example.com is already existent in the system", exception.Message);
    }
}