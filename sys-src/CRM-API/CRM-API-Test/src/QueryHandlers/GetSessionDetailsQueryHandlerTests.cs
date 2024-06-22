using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using CRM_API.EntityFramework;
using CRM_API.Queries;
using CRM_API.QueryHandlers;
using Microsoft.Extensions.Configuration;
using NV_CRM_Service.Aggregates;

public class GetSessionDetailsQueryHandlerTests
{
    private readonly Mock<UserOrm> _userORMMock;
    private readonly GetSessionDetailsQueryHandler _handler;

    public GetSessionDetailsQueryHandlerTests()
    {
        _userORMMock = new Mock<UserOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new GetSessionDetailsQueryHandler(_userORMMock.Object);
    }

    [Fact]
    public async Task Handle_ValidSessionId_ReturnsLoginSession()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var loginSession = new LoginSession
        {
            Id = sessionId,
            UserId = Guid.NewGuid(),
            Role = User.Role.User
        };

        _userORMMock.Setup(u => u.GetSessionById(sessionId)).ReturnsAsync(loginSession);

        var query = new GetSessionDetailsQuery { SessionId = sessionId };

        // Act
        var result = await _handler.Handle(query);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(sessionId, result.Id);
        _userORMMock.Verify(u => u.GetSessionById(sessionId), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidSessionId_ReturnsNull()
    {
        // Arrange
        var sessionId = Guid.NewGuid();

        _userORMMock.Setup(u => u.GetSessionById(sessionId)).ReturnsAsync((LoginSession)null);

        var query = new GetSessionDetailsQuery { SessionId = sessionId };

        // Act
        var result = await _handler.Handle(query);

        // Assert
        Assert.Null(result);
        _userORMMock.Verify(u => u.GetSessionById(sessionId), Times.Once);
    }
}