using System;
using System.Threading.Tasks;
using CRM_API.Aggregates.PaymentAggregates;
using CRM_API.EntityFramework;
using Microsoft.Extensions.Configuration;
using Moq;
using NV_CRM_Service.Commands;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.DataTransferObjects;
using Xunit;

public class CreateCreditCardCommandHandlerTests
{
    private readonly Mock<PaymentOrm> _paymentORMMock;
    private readonly CreateCreditCardCommandHandler _handler;

    public CreateCreditCardCommandHandlerTests()
    {
        _paymentORMMock = new Mock<PaymentOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new CreateCreditCardCommandHandler(_paymentORMMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCreditCard_ReturnsGuid()
    {
        // Arrange
        var command = new CreateCreditCardCommand
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Dto = new CreateCreditCardDto
            {
                CardNumber = "1234567812345678",
                CardHolder = "John Doe",
                ExpiryMonth = DateTime.Now.Month + 1,
                ExpiryYear = DateTime.Now.Year,
                Cvc = "123",
                CardType = "Visa"
            }
        };

        var creditCard = new CreditCard
        {
            Id = command.Id,
            UserId = command.UserId,
            CardType = command.Dto.CardType,
            CardNumber = command.Dto.CardNumber,
            CardHolderName = command.Dto.CardHolder,
            ExpirationDate = command.Dto.ExpiryMonth + "/" + command.Dto.ExpiryYear,
            Cvc = command.Dto.Cvc,
        };

        _paymentORMMock.Setup(p => p.Add(It.IsAny<CreditCard>())).ReturnsAsync(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command);

        // Assert
        Assert.IsType<Guid>(result);
        _paymentORMMock.Verify(p => p.Add(It.Is<CreditCard>(c =>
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
        var command = new CreateCreditCardCommand()
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Dto = new CreateCreditCardDto
            {
                CardNumber = "1234567812345678",
                CardHolder = "John Doe",
                ExpiryMonth = DateTime.Now.Month,
                ExpiryYear = DateTime.Now.Year - 1,
                Cvc = "123",
                CardType = "Visa"
            }
        };
        
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
    }

    [Fact]
    public async Task Handle_ExpiredCreditCardByMonth_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand()
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Dto = new CreateCreditCardDto
            {
                CardNumber = "1234567812345678",
                CardHolder = "John Doe",
                ExpiryMonth = DateTime.Now.Month - 1,
                ExpiryYear = DateTime.Now.Year,
                Cvc = "123",
                CardType = "Visa"
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
    }

    [Fact]
    public async Task Handle_InvalidCardNumber_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Dto = new CreateCreditCardDto
            {
                CardNumber = "123",
                CardHolder = "John Doe",
                ExpiryMonth = DateTime.Now.Month + 1,
                ExpiryYear = DateTime.Now.Year,
                Cvc = "123",
                CardType = "Visa"
            }
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
        Assert.Equal("Invalid card number", exception.Message);
    }

    [Fact]
    public async Task Handle_InvalidCVC_ThrowsException()
    {
        // Arrange
        var command = new CreateCreditCardCommand
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Dto = new CreateCreditCardDto
            {
                CardNumber = "1234567812345678",
                CardHolder = "John Doe",
                ExpiryMonth = DateTime.Now.Month + 1,
                ExpiryYear = DateTime.Now.Year,
                Cvc = "12",
                CardType = "Visa"
            }
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
        Assert.Equal("Invalid CVV", exception.Message);
    }
}
