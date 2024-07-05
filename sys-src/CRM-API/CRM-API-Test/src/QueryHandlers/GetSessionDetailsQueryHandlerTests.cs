using CRM_API.Aggregates.UserAggregates;
using CRM_API.EntityFramework;
using CRM_API.Queries;
using CRM_API.QueryHandlers;
using Microsoft.Extensions.Configuration;
using Moq;

namespace CRM_API_Test.QueryHandlers;

public class GetSessionDetailsQueryHandlerTests
{
    private readonly Mock<UserOrm> _userOrmMock;
    private readonly GetSessionDetailsQueryHandler _handler;

    public GetSessionDetailsQueryHandlerTests()
    {
        _userOrmMock = new Mock<UserOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new GetSessionDetailsQueryHandler(_userOrmMock.Object);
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

        _userOrmMock.Setup(u => u.GetSessionById(sessionId)).ReturnsAsync(loginSession);

        var query = new GetSessionDetailsQuery(sessionId);

        // Act
        var result = await _handler.Handle(query);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(sessionId, result.Id);
        _userOrmMock.Verify(u => u.GetSessionById(sessionId), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidSessionId_ReturnsNull()
    {
        // Arrange
        var sessionId = Guid.NewGuid();

        _userOrmMock.Setup(u => u.GetSessionById(sessionId)).ReturnsAsync((LoginSession)null!);

        var query = new GetSessionDetailsQuery(sessionId);

        // Act
        var result = await _handler.Handle(query);

        // Assert
        Assert.Null(result);
        _userOrmMock.Verify(u => u.GetSessionById(sessionId), Times.Once);
    }
}