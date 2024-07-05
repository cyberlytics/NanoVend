using System.Net;
using System.Text.Json;
using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.Controllers;
using CRM_API.DataTransferObjects;
using CRM_API.Queries;
using CRM_API.QueryHandlers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.Protected;

namespace CRM_API_Test.Controllers;

public class AddressManagementControllerTests
{
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly Mock<ICreateAddressCommandHandler> _createAddressCommandHandlerMock;
    private readonly Mock<IGetAddressQueryHandler> _getAddressQueryHandlerMock;
    private readonly AddressManagementController _controller;

    public AddressManagementControllerTests()
    {
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(new LoginSession { UserId = Guid.NewGuid() }))
            });

        var httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _getAddressQueryHandlerMock = new Mock<IGetAddressQueryHandler>();
        _createAddressCommandHandlerMock = new Mock<ICreateAddressCommandHandler>();
        _controller = new AddressManagementController(httpClient, _createAddressCommandHandlerMock.Object, _getAddressQueryHandlerMock.Object);
    }

    [Fact]
    public async Task CreateAddress_ReturnsCreatedResult_WhenSuccessful()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var dto = new CreateAddressDto(new CreateShippingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"), true, new CreateBillingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"));
        var commandResult =
            new GetAddressDto(new GetShippingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"),
                new GetBillingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"));

        _createAddressCommandHandlerMock
            .Setup(handler => handler.Handle(It.IsAny<CreateAddressCommand>()))
            .ReturnsAsync(commandResult);

        // Act
        var result = await _controller.CreateAddress(sessionId, dto);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result);
        Assert.Equal(commandResult, createdResult.Value);
    }

    [Fact]
    public async Task CreateAddress_ReturnsStatusCodeResult_WhenSessionDetailsRequestFails()
    {
        // Arrange
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound,
                ReasonPhrase = "Not Found"
            });

        var sessionId = Guid.NewGuid();
        var dto = new CreateAddressDto(new CreateShippingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"), true, new CreateBillingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"));

        // Act
        var result = await _controller.CreateAddress(sessionId, dto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal((int)HttpStatusCode.NotFound, statusCodeResult.StatusCode);
        Assert.Equal("Not Found", statusCodeResult.Value);
    }

    [Fact]
    public async Task CreateAddress_ReturnsBadRequest_WhenCommandHandlerThrowsArgumentException()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var dto = new CreateAddressDto(new CreateShippingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"), true, new CreateBillingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"));

        _createAddressCommandHandlerMock
            .Setup(handler => handler.Handle(It.IsAny<CreateAddressCommand>()))
            .ThrowsAsync(new ArgumentException("Invalid data"));

        // Act
        var result = await _controller.CreateAddress(sessionId, dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid data", badRequestResult.Value);
    }
    
    [Fact]
    public async Task GetAddress_ReturnsOkResult_WithValidAddresses()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var queryResult = new List<GetAddressDto>
        {
            new GetAddressDto(new GetShippingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"),
                new GetBillingAddressDto("Test Street", "123", 12345, "Test City", "Test Country"))
        };
        
        _getAddressQueryHandlerMock
            .Setup(handler => handler.handle(It.IsAny<GetAddressQuery>()))
            .ReturnsAsync(queryResult);

        // Act
        var result = await _controller.GetAddress(sessionId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(queryResult, okResult.Value);
    }
}