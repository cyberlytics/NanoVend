using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.Protected;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.Controllers;
using NV_CRM_Service.DataTransferObjects;
using Xunit;

public class AddressManagementControllerTests
{
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly HttpClient _httpClient;
    private readonly Mock<ICreateAddressCommandHandler> _createAddressCommandHandlerMock;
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

        _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _createAddressCommandHandlerMock = new Mock<ICreateAddressCommandHandler>();
        _controller = new AddressManagementController(_httpClient, _createAddressCommandHandlerMock.Object);
    }

    [Fact]
    public async Task CreateAddress_ReturnsCreatedResult_WhenSuccessful()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var dto = new CreateAddressDTO();
        var commandResult = new GetAddressDTO()
        {
            BillingAddress = new GetBillingAddressDTO()
            {
                City = "Test City",
                Country = "Test Country",
                Street = "Test Street",
                ZipCode = 12345,
                HouseNumber = "123"
            },
            ShippingAddress = new GetShippingAddressDTO()
            {
                City = "Test City",
                Country = "Test Country",
                Street = "Test Street",
                ZipCode = 12345,
                HouseNumber = "123"
            }
        };

        _createAddressCommandHandlerMock
            .Setup(handler => handler.handle(It.IsAny<CreateAddressCommand>(), It.IsAny<Guid>()))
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
        var dto = new CreateAddressDTO();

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
        var dto = new CreateAddressDTO();

        _createAddressCommandHandlerMock
            .Setup(handler => handler.handle(It.IsAny<CreateAddressCommand>(), It.IsAny<Guid>()))
            .ThrowsAsync(new ArgumentException("Invalid data"));

        // Act
        var result = await _controller.CreateAddress(sessionId, dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid data", badRequestResult.Value);
    }
}
