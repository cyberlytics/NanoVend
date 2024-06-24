using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CRM_API.EntityFramework;
using Microsoft.Extensions.Configuration;
using Moq;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;
using NV_CRM_Service.Services;
using Xunit;

public class CreateUserCommandHandlerTests
{
    private readonly Mock<UserORM> _userServiceMock;
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _userServiceMock = new Mock<UserORM>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new CreateUserCommandHandler(_userServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsGetUserDTO_WhenSuccessful()
    {
        // Arrange
        var command = new CreateUserCommand(Guid.NewGuid(),new CreateUserDTO { EMailAddress = "test@example.com", Password = "password", FirstName = "John", LastName = "Doe", PhoneNumber = "1234567890" });
        var sessionId = Guid.NewGuid();
        var user = new User { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe", EMailAddress = "test@example.com", UserRole = User.Role.User };

        _userServiceMock.Setup(service => service.GetByEmail(command.Dto.EMailAddress)).Returns(new List<User>());
        _userServiceMock.Setup(service => service.CreateUserORM(command)).Returns(user);
        _userServiceMock.Setup(service => service.CreateSession(user.Id, sessionId, user.UserRole)).Returns(new LoginSession(){ UserId = user.Id, Role = user.UserRole, Id = sessionId});

        // Mock the static method EMailService.SendEmail
        var emailServiceMock = new Mock<EMailService>();
        emailServiceMock.Setup(service => service.SendEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));

        // Act
        var result = await _handler.handle(command, sessionId);

        // Assert
        Assert.Equal(user.FirstName, result.FirstName);
        Assert.Equal(user.LastName, result.LastName);
    }

    [Fact]
    public async Task Handle_ThrowsArgumentException_WhenEmailAlreadyExists()
    {
        // Arrange
        var command = new CreateUserCommand(Guid.NewGuid(), new CreateUserDTO { EMailAddress = "test@example.com", Password = "password", FirstName = "John", LastName = "Doe", PhoneNumber = "1234567890" });
        var sessionId = Guid.NewGuid();

        _userServiceMock.Setup(service => service.GetByEmail(command.Dto.EMailAddress)).Returns(new List<User> { new User() });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _handler.handle(command, sessionId));
        Assert.Equal("The Email test@example.com is already existent in the system", exception.Message);
    }
}
