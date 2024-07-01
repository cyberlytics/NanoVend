using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Api.CRM;
using OrderProcessingAPI.Controllers;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class ShippingControllerTests
{
    private Mock<ILogger<ShippingController>> _mockLogger;
    private Mock<IShippingService> _mockShippingService;
    private Mock<ICrmApiClient> _mockCrmApiClient;
    private ShippingController _controller;

    [SetUp]
    public void SetUp()
    {
        var mockMongoClient = new Mock<IMongoClient>();
        var mockDatabase = new Mock<IMongoDatabase>();
        mockMongoClient.Setup(c => c.GetDatabase(It.IsAny<string>(), 
            It.IsAny<MongoDatabaseSettings>())).Returns(mockDatabase.Object);
        var mockCollection = new Mock<IMongoCollection<ShippingOption>>();
        mockDatabase.Setup(d => d.GetCollection<ShippingOption>(It.IsAny<string>(), 
            It.IsAny<MongoCollectionSettings>())).Returns(mockCollection.Object);
        _mockLogger = new Mock<ILogger<ShippingController>>();
        _mockShippingService = new Mock<IShippingService>();
        _mockCrmApiClient = new Mock<ICrmApiClient>();
        _controller = new ShippingController(_mockShippingService.Object, _mockLogger.Object, _mockCrmApiClient.Object);
    }

    [Test]
    public async Task GetShippingOptions_ReturnsOkResultWithShippingOptions()
    {
        var shippingOptions = new List<ShippingOption>
        {
            new() { Id = "1", Name = "Standard", Price = new decimal(5.00), DeliveryDays = 3}
        };
        _mockShippingService.Setup(s => s.GetShippingOptions()).ReturnsAsync(shippingOptions);

        var result = await _controller.GetShippingOptions();
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(okResult?.StatusCode, Is.EqualTo(200));
            Assert.That(okResult?.Value, Is.EqualTo(shippingOptions));
        });
    }
    
    [Test]
    public async Task AddShippingOption_ReturnsCreatedResult_WhenUserIsAdmin()
    {
        var newOption = new ShippingOption { Id = "2", Name = "Express", Price = new decimal(15.00), DeliveryDays = 1};
        var sessionId = Guid.NewGuid();

        _mockCrmApiClient.Setup(c => c.GetRole(sessionId.ToString())).ReturnsAsync((int)Role.Administrator);
        _mockShippingService.Setup(s => s.AddShippingOption(newOption)).Returns(Task.CompletedTask);
        
        var result = await _controller.AddShippingOption(newOption, sessionId);
        
        Assert.IsInstanceOf<CreatedAtActionResult>(result);
        var createdResult = result as CreatedAtActionResult;
        Assert.Multiple(() =>
        {
            Assert.That(createdResult?.StatusCode, Is.EqualTo(201));
            Assert.That(createdResult?.ActionName, Is.EqualTo("GetShippingOptions"));
            Assert.That(createdResult?.Value, Is.EqualTo(newOption));
        });
    }
    
    [Test]
    public async Task AddShippingOption_ReturnsBadRequest_WhenUserIsNotAdmin()
    {
        var newOption = new ShippingOption { Id = "2", Name = "Express", Price = new decimal(15.00), DeliveryDays = 1};
        var sessionId = Guid.NewGuid();

        _mockCrmApiClient.Setup(c => c.GetRole(sessionId.ToString())).ReturnsAsync((int)Role.User);

        var result = await _controller.AddShippingOption(newOption, sessionId);
        
        Assert.IsInstanceOf<BadRequestObjectResult>(result);
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.StatusCode, Is.EqualTo(400));
    }
    
    [Test]
    public async Task AddShippingOption_ReturnsInternalServerError()
    {
        var newOption = new ShippingOption { Id = "2", Name = "Express", Price = new decimal(15.00), DeliveryDays = 1};
        var sessionId = Guid.NewGuid();
        const string errMsg = "An unexpected error occurred while adding a shipping option";

        _mockCrmApiClient.Setup(c => c.GetRole(sessionId.ToString())).ReturnsAsync((int)Role.Administrator);
        _mockShippingService.Setup(s => s.AddShippingOption(newOption)).Throws(new Exception(errMsg));
        
        var result = await _controller.AddShippingOption(newOption, sessionId);

        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = result as ObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult?.Value, Is.EqualTo(errMsg));
        });
    }
    
    [Test]
    public async Task DeleteShippingOption_ReturnsBadRequest_WhenUserIsNotAdmin()
    {
        const string optionId = "1";
        var sessionId = Guid.NewGuid();

        _mockCrmApiClient.Setup(c => c.GetRole(sessionId.ToString())).ReturnsAsync((int)Role.User);

        var result = await _controller.DeleteShippingOption(optionId, sessionId);
        
        Assert.IsInstanceOf<BadRequestObjectResult>(result);
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.StatusCode, Is.EqualTo(400));
    }
    
    [Test]
    public async Task DeleteShippingOption_ReturnsOkResult_WhenDeletionIsSuccessful()
    {
        const string optionId = "1";
        var sessionId = Guid.NewGuid();

        _mockCrmApiClient.Setup(c => c.GetRole(sessionId.ToString())).ReturnsAsync((int)Role.Administrator);
        _mockShippingService.Setup(s => s.DeleteShippingOption(optionId)).Returns(Task.CompletedTask);
        
        var result = await _controller.DeleteShippingOption(optionId, sessionId);

        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result);
        var okResult = result as OkObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(okResult?.StatusCode, Is.EqualTo(200));
            Assert.That(okResult?.Value, Is.EqualTo($"Shipping option with ID {optionId} has been successfully deleted."));
        });
    }
    
    [Test]
    public async Task DeleteShippingOption_ReturnsInternalServerError()
    {
        const string optionId = "1";
        var sessionId = Guid.NewGuid();
        const string errMsg = "An unexpected error occurred while deleting a shipping option";

        _mockCrmApiClient.Setup(c => c.GetRole(sessionId.ToString())).ReturnsAsync((int)Role.Administrator);
        _mockShippingService.Setup(s => s.DeleteShippingOption(optionId)).Throws(new Exception(errMsg));
        
        var result = await _controller.DeleteShippingOption(optionId, sessionId);

        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = result as ObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult?.Value, Is.EqualTo(errMsg));
        });
    }
}