using CRM_API.Queries;
using CRM_API.QueryHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.Controllers;
using NV_CRM_Service.DataTransferObjects;

namespace CRM_API_Test.Controllers;

public class UserManagementControllerTests
{
    private Mock<ICreateUserCommandHandler>? _mockCreateUserCommandHandler;
    private Mock<ILoginCommandHandler>? _mockLoginCommandHandler;
    private Mock<IGetSessionDetailsQueryHandler> _mockGetSessionDetailsQueryHandler;
    private UserManagementController _controller;

    
    [Theory]
    [InlineData()]
    public async void GetSessionIdShouldReturnExpected()
    {
        var mockHandler = new Mock<ICreateUserCommandHandler>();
        var mockLoginHandler = new Mock<ILoginCommandHandler>();
        var controller = new UserManagementController(null, null, null);
        // Act
        var result =  await controller.GetSessionId();
        
        // Assert
        Assert.NotNull(result);
        Assert.IsType<OkObjectResult>(result);
        var okResult = result as OkObjectResult;
        Assert.IsType<Guid>(okResult.Value);
    }
    
    [Fact]
    public async Task GetSessionDetails_ReturnsOkResult_WithExpectedResponse()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var expectedResponse = new LoginSession()
        {
            UserId = Guid.NewGuid(),
            Id = sessionId,
            Role = User.Role.User
        };

        var mockHandler = new Mock<IGetSessionDetailsQueryHandler>();
        mockHandler.Setup(h => h.Handle(It.IsAny<GetSessionDetailsQuery>()))
            .ReturnsAsync(expectedResponse);

        var controller = new UserManagementController(null,null,mockHandler.Object);

        // Act
        var result = await controller.GetSessionDetails(sessionId, CancellationToken.None) as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(expectedResponse, result.Value);
    }
    
    [Fact]
    public async void CreateUserShouldReturnExpected()
    {
        // Arrange
        var mockHandler = new Mock<ICreateUserCommandHandler>();
        var mockLoginHandler = new Mock<ILoginCommandHandler>();
        var expectedUserDto = new GetUserDTO
        {
            FirstName = "Test",
            LastName = "Executioner"
        };
        var sessionId = Guid.NewGuid();
        var createUserDto = new CreateUserDTO
        {
            FirstName = "Test",
            LastName = "Executioner",
            EMailAddress = "test@example.com",
            Password = "password",
            PhoneNumber = "0"
        };
        var createUserCommand = new CreateUserCommand(createUserDto);

        mockHandler.Setup(handler => handler.handle(It.IsAny<CreateUserCommand>(), It.IsAny<Guid>()))
            .ReturnsAsync(expectedUserDto);

        
        var controller = new UserManagementController(mockHandler.Object, mockLoginHandler.Object, null);

        // Act
        var result = await controller.CreateUser(sessionId, createUserDto);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result);
        var returnValue = createdResult.Value as GetUserDTO;
        Assert.Equal(expectedUserDto.FirstName, returnValue.FirstName);
        Assert.Equal(expectedUserDto.LastName, returnValue.LastName);
    }
    
    [Fact]
    public async Task CreateUser_ReturnsBadRequest_OnArgumentException()
    {
        // Arrange
        var mockHandler = new Mock<ICreateUserCommandHandler>();
        var mockLoginHandler = new Mock<ILoginCommandHandler>();
        var sessionId = Guid.NewGuid();
        var createUserDto = new CreateUserDTO { /* Initialize properties */ };

        mockHandler.Setup(handler => handler.handle(It.IsAny<CreateUserCommand>(), It.IsAny<Guid>()))
            .ThrowsAsync(new ArgumentException("Invalid argument"));

        var controller = new UserManagementController(mockHandler.Object, mockLoginHandler.Object,null );

        // Act
        var result = await controller.CreateUser(sessionId, createUserDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid argument", badRequestResult.Value);
    }
    
    [Fact]
    public async Task LoginUser_ReturnsCreatedResult()
    {
        // Arrange
        var mockHandler = new Mock<ICreateUserCommandHandler>();
        var mockLoginHandler = new Mock<ILoginCommandHandler>();
        var sessionId = Guid.NewGuid();
        var expectedSession = new LoginSession()
        {
            UserId   = Guid.Parse("39785a2f-4427-465e-94d1-6d898fecb588"),
            Id = sessionId
        };
        var loginDto = new GetLoginDTO
        {
            EMailAddress = "test@example.com",
            Password = "password"
        };
        var loginCommand = new LoginCommand(loginDto);

        mockLoginHandler.Setup(handler => handler.handle(It.IsAny<LoginCommand>(), It.IsAny<Guid>()))
            .ReturnsAsync(expectedSession);

        var controller = new UserManagementController(mockHandler.Object, mockLoginHandler.Object,null);

        // Act
        var result = await controller.LoginUser(sessionId, loginDto);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result);
        var returnValue = createdResult.Value as LoginSession;
        Assert.NotNull(returnValue);
        Assert.Equal(expectedSession.Id, returnValue.Id);
        Assert.Equal(expectedSession.Role, returnValue.Role);
        Assert.Equal(expectedSession.UserId, returnValue.UserId);
    }

    [Fact]
    public async Task LoginUser_ReturnsBadRequest_OnException()
    {
        // Arrange
        var mockHandler = new Mock<ICreateUserCommandHandler>();
        var mockLoginHandler = new Mock<ILoginCommandHandler>();
        var sessionId = Guid.NewGuid();
        var loginDto = new GetLoginDTO
        {
            EMailAddress = "test@example.com",
            Password = "password"
        };

        mockLoginHandler.Setup(handler => handler.handle(It.IsAny<LoginCommand>(), sessionId))
            .ThrowsAsync(new Exception("Login failed"));

        var controller = new UserManagementController(mockHandler.Object, mockLoginHandler.Object,null);

        // Act
        var result = await controller.LoginUser(sessionId, loginDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Login failed", badRequestResult.Value);
    }
}