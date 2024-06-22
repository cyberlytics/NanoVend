using System;
using System.Threading.Tasks;
using CRM_API.Aggregates.AddressAggregates;
using CRM_API.EntityFramework;
using Microsoft.Extensions.Configuration;
using Moq;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;
using Xunit;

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
        var command = new CreateAddressCommand(new CreateAddressDto()
        {
            ShippingAddress = new CreateShippingAddressDto()
            {
                City = "Test City",
                Country = "Test Country",
                HouseNumber = "Test House Number",
                Street = "Test Street",
                ZipCode = 12345
            },
            SameAsShipping = true
        }, new LoginSession { UserId = Guid.NewGuid() });
        var userId = Guid.NewGuid();
        var expectedAddressDTO = new GetAddressDto()
        {
            ShippingAddress = new GetShippingAddressDto()
            {
                City = "Test City",
                Country = "Test Country",
                HouseNumber = "Test House Number",
                Street = "Test Street",
                ZipCode = 12345
            },
            BillingAddress = new GetBillingAddressDto()
            {
                City = "Test City",
                Country = "Test Country",
                HouseNumber = "Test House Number",
                Street = "Test Street",
                ZipCode = 12345
            }
        };

        _addressServiceMock
            .Setup(service => service.CreateAddress(command))
            .ReturnsAsync(expectedAddressDTO);

        // Act
        var result = await _handler.Handle(command);

        // Assert
        Assert.Equal(expectedAddressDTO, result);
    }

    [Fact]
    public async Task Handle_ThrowsException_WhenAddressServiceFails()
    {
        // Arrange
        var command = new CreateAddressCommand(new CreateAddressDto(), new LoginSession { UserId = Guid.NewGuid() });
        var userId = Guid.NewGuid();

        _addressServiceMock
            .Setup(service => service.CreateAddress(command))
            .ThrowsAsync(new Exception("Service failure"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command));
        Assert.Equal("Service failure", exception.Message);
    }
}