using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;
using Microsoft.Extensions.Configuration;
using Moq;

namespace CRM_API_Test.CommandHandlers;

public class CreateAddressCommandHandlerTests
{
    private readonly Mock<AddressOrm> _addressServiceMock;
    private readonly CreateAddressCommandHandler _handler;

    public CreateAddressCommandHandlerTests()
    {
        _addressServiceMock = new Mock<AddressOrm>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new CreateAddressCommandHandler(_addressServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsGetAddressDTO_WhenSuccessful()
    {
        // Arrange
        var dto = new CreateAddressDto(new CreateShippingAddressDto("Test Street", "Test House Number", 12345, "Test City", "Test Country"), true, new CreateBillingAddressDto("Test Street", "Test House Number", 12345, "Test City", "Test Country"));
        var command = new CreateAddressCommand(dto, new LoginSession());
        var expectedAddressDto = new GetAddressDto(new GetShippingAddressDto("Test Street", "Test House Number", 12345, "Test City", "Test Country"), new GetBillingAddressDto("Test Street", "Test House Number", 12345, "Test City", "Test Country"));

        _addressServiceMock
            .Setup(service => service.CreateAddress(command))
            .ReturnsAsync(expectedAddressDto);

        // Act
        var result = await _handler.Handle(command);

        // Assert
        Assert.Equal(expectedAddressDto, result);
    }

    [Fact]
    public async Task Handle_ThrowsException_WhenAddressServiceFails()
    {
        // Arrange
        var command = new CreateAddressCommand(new CreateAddressDto(new CreateShippingAddressDto("Test Street", "Test House Number", 12345, "Test City", "Test Country"), true, null), new LoginSession { UserId = Guid.NewGuid() });

        _addressServiceMock
            .Setup(service => service.CreateAddress(command))
            .ThrowsAsync(new Exception("Service failure"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
        Assert.Equal("Service failure", exception.Message);
    }
}