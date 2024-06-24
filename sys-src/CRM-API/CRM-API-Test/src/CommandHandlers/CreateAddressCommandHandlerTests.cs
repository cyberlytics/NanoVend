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
    private readonly Mock<AddressORM> _addressServiceMock;
    private readonly CreateAddressCommandHandler _handler;

    public CreateAddressCommandHandlerTests()
    {
        _addressServiceMock = new Mock<AddressORM>(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _handler = new CreateAddressCommandHandler(_addressServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsGetAddressDTO_WhenSuccessful()
    {
        // Arrange
        var command = new CreateAddressCommand(new CreateAddressDTO(), new LoginSession { UserId = Guid.NewGuid() });
        var userId = Guid.NewGuid();
        var expectedAddressDTO = new GetAddressDTO();

        _addressServiceMock
            .Setup(service => service.CreateAddress(command, userId))
            .ReturnsAsync(expectedAddressDTO);

        // Act
        var result = await _handler.handle(command, userId);

        // Assert
        Assert.Equal(expectedAddressDTO, result);
    }

    [Fact]
    public async Task Handle_ThrowsException_WhenAddressServiceFails()
    {
        // Arrange
        var command = new CreateAddressCommand(new CreateAddressDTO(), new LoginSession { UserId = Guid.NewGuid() });
        var userId = Guid.NewGuid();

        _addressServiceMock
            .Setup(service => service.CreateAddress(command, userId))
            .ThrowsAsync(new Exception("Service failure"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.handle(command, userId));
        Assert.Equal("Service failure", exception.Message);
    }
}