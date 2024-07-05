using System.Net;
using System.Text.Json;
using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.Controllers;
using CRM_API.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.Protected;

namespace CRM_API_Test.Controllers;

public class PaymentManagementControllerTests
{
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly Mock<ICreateCreditCardCommandHandler> _createCreditCardCommandHandlerMock;
    private readonly PaymentManagementController _controller;

    public PaymentManagementControllerTests()
    {
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        var httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _createCreditCardCommandHandlerMock = new Mock<ICreateCreditCardCommandHandler>();
        _controller = new PaymentManagementController(httpClient, _createCreditCardCommandHandlerMock.Object);
    }

    [Fact]
    public async Task CreateCreditCard_Success_ReturnsCreated()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var dto = new CreateCreditCardDto("Visa", "1234567812345678", "John Doe", DateTime.Now.Month + 1, DateTime.Now.Year, "123");
        var loginSession = new LoginSession()
        {
            Id = sessionId,
            UserId = Guid.NewGuid(),
            Role = User.Role.User
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(loginSession))
            });

        _createCreditCardCommandHandlerMock.Setup(h => h.Handle(It.IsAny<CreateCreditCardCommand>()))
            .ReturnsAsync(loginSession.UserId);

        // Act
        var result = await _controller.CreateCreditCard(sessionId, dto);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result);
        Assert.Equal("about:blank", createdResult.Location);
    }

    [Fact]
    public async Task CreateCreditCard_InvalidSession_ReturnsError()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var dto = new CreateCreditCardDto("Visa", "1234567812345678", "John Doe", DateTime.Now.Month + 1, DateTime.Now.Year, "123");

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound,
                ReasonPhrase = "Session not found"
            });

        // Act
        var result = await _controller.CreateCreditCard(sessionId, dto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal((int)HttpStatusCode.NotFound, statusCodeResult.StatusCode);
        Assert.Equal("Session not found", statusCodeResult.Value);
    }

    [Fact]
    public async Task CreateCreditCard_CommandHandlerThrowsException_ReturnsBadRequest()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var dto = new CreateCreditCardDto("Visa", "1234567812345678", "John Doe", DateTime.Now.Month + 1, DateTime.Now.Year, "123");
        var loginSession = new LoginSession();

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(loginSession))
            });

        _createCreditCardCommandHandlerMock.Setup(h => h.Handle(It.IsAny<CreateCreditCardCommand>()))
            .ThrowsAsync(new ArgumentException("Invalid credit card info"));

        // Act
        var result = await _controller.CreateCreditCard(sessionId, dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid credit card info", badRequestResult.Value);
    }
}