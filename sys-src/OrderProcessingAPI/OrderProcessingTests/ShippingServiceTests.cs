using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class ShippingServiceTests
{
    private Mock<IMongoCollection<ShippingOption>> _mockCollection;
    private ShippingService _service;

    [SetUp]
    public void Setup()
    {
        var mockClient = new Mock<IMongoClient>();
        var mockDatabase = new Mock<IMongoDatabase>();
        _mockCollection = new Mock<IMongoCollection<ShippingOption>>();

        mockClient.Setup(c => c.GetDatabase(It.IsAny<string>(), null))
            .Returns(mockDatabase.Object);
        mockDatabase.Setup(d => d.GetCollection<ShippingOption>(It.IsAny<string>(), null))
            .Returns(_mockCollection.Object);

        _service = new ShippingService(mockClient.Object, "testDb", "ShippingOptions");
    }

    [Test]
    public async Task GetShippingOptions_ReturnsAllShippingOptions()
    {
        var mockCursor = new Mock<IAsyncCursor<ShippingOption>>();
        var shippingOptions = new List<ShippingOption>
        {
            new ShippingOption { Id = "1", Name = "Standard", Price = new decimal(5.00), DeliveryDays = 3},
            new ShippingOption { Id = "2", Name = "Express", Price = new decimal(15.00), DeliveryDays = 1}
        };
        
        mockCursor.SetupSequence(c => c.MoveNextAsync(default))
            .ReturnsAsync(true)
            .ReturnsAsync(false);
        mockCursor.Setup(c => c.Current).Returns(shippingOptions);
        _mockCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<ShippingOption>>(), 
                It.IsAny<FindOptions<ShippingOption>>(), 
                default))
            .ReturnsAsync(mockCursor.Object);

       var result = await _service.GetShippingOptions();

       Assert.That(result, Has.Count.EqualTo(2));
       Assert.That(result[0].Name, Is.EqualTo("Standard"));
    }

    [Test]
    public async Task AddShippingOption_AddsOptionSuccessfully()
    {
        var newOption = new ShippingOption { Id = "1", Name = "Standard", Price = new decimal(5.00), DeliveryDays = 3 };
        _mockCollection.Setup(c => c.InsertOneAsync(newOption, null, default)).Returns(Task.CompletedTask);
        
        await _service.AddShippingOption(newOption);
        _mockCollection.Verify(c => c.InsertOneAsync(It.IsAny<ShippingOption>(), null, default), Times.Once());
    }
    
    [Test]
    public async Task DeleteShippingOption_DeletesOptionSuccessfully()
    {
        _mockCollection.Setup(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<ShippingOption>>(), default))
            .ReturnsAsync(new DeleteResult.Acknowledged(1));
        
        await _service.DeleteShippingOption("1");
        
        _mockCollection.Verify(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<ShippingOption>>(), default), Times.Once());
    }

    [Test]
    public void DeleteShippingOption_ThrowsException_IfOptionNotFound()
    {
        _mockCollection.Setup(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<ShippingOption>>(), default))
            .ReturnsAsync(new DeleteResult.Acknowledged(0));

        Assert.ThrowsAsync<Exception>(() => _service.DeleteShippingOption("999"));
    }
}