using CRM_API.Aggregates.PaymentAggregates;
using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;
using Microsoft.Extensions.Configuration;
using Moq;

namespace CRM_API_Test.CommandHandlers;

public class CreateCreditCardCommandHandlerTests
{
    private readonly Mock<PaymentOrm> _paymentOrmMock;
    private readonly CreateCreditCardCommandHandler _handler;

    public CreateCreditCardCommandHandlerTests()
    {
        _paymentOrmMock = new Mock<PaymentOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new CreateCreditCardCommandHandler(_paymentOrmMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCreditCard_ReturnsGuid()
    {
        // Arrange
        var command = new CreateCreditCardCommand(new CreateCreditCardDto("Visa","1234567812345678", "John Doe", DateTime.Now.Month + 1, DateTime.Now.Year, "123" ), new LoginSession());

        _paymentOrmMock.Setup(p => p.Add(It.IsAny<CreditCard>())).ReturnsAsync(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command);

        // Assert
        Assert.IsType<Guid>(result);
        _paymentOrmMock.Verify(p => p.Add(It.Is<CreditCard>(c =>
            c.CardNumber == command.Dto.CardNumber &&
            c.CardHolderName == command.Dto.CardHolder &&
            c.ExpirationDate == command.Dto.ExpiryMonth + "/" + command.Dto.ExpiryYear &&
            c.Cvc == command.Dto.Cvc
        )), Times.Once);
    }

    [Fact]
    public async Task Handle_ExpiredCreditCardByYear_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand(
            new CreateCreditCardDto("Visa", "1234567812345678", "John Doe", DateTime.Now.Month, DateTime.Now.Year - 1,
                "123"), new LoginSession());
        
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
    }

    [Fact]
    public async Task Handle_ExpiredCreditCardByMonth_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand(new CreateCreditCardDto("Visa", "1234567812345678", "John Doe", DateTime.Now.Month - 1, DateTime.Now.Year, "123"), new LoginSession());

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
    }

    [Fact]
    public async Task Handle_InvalidCardNumber_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand(
            new CreateCreditCardDto("Visa", "123", "John Doe", DateTime.Now.Month + 1, DateTime.Now.Year, "123"),
            new LoginSession());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
        Assert.Equal("Invalid card number", exception.Message);
    }

    [Fact]
    public async Task Handle_InvalidCVC_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand(
            new CreateCreditCardDto("Visa", "1234567812345678", "John Doe", DateTime.Now.Month + 1, DateTime.Now.Year,
                "12"), new LoginSession());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
        Assert.Equal("Invalid CVV", exception.Message);
    }
}