using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CatalogAPI;
using CatalogAPI.Service;
using NUnit.Framework;
using CatalogAPI.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using Moq;
using NUnit.Framework.Legacy;

namespace CatalogAPITests.Service;

[TestFixture]
[TestOf(typeof(ProductService))]
public class ProductServiceTest
{
    private ProductService _service;
    private Mock<IDbLayer> _mockDb;

    [SetUp]
    public void Setup()
    {
        _mockDb = new Mock<IDbLayer>();
        
        _mockDb.Setup(db => db.Create(It.IsAny<Product>()))
            .Returns(Task.FromResult(new Product()));
        
        _service = new ProductService(_mockDb.Object);
    }
    
    [Test]
    public async Task GetProductSuccess()
    {
        // Arrange
        var product = new Product()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description",
            Price = 100
        };
        var id = ObjectId.GenerateNewId();
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        
        // Act
        var result = await _service.GetProductAsync(id.ToString());
        
        // Assert
        _mockDb.Verify(d => d.Get(It.IsAny<FilterDefinition<Product>>()), Times.Once);
        Assert.That(product.Name == result.Name, "Name is equal");
        Assert.That(product.Manufacturer == result.Manufacturer, "Manufacturer is equal");
    }
    
    [Test]
    public async Task GetProductFailure()
    {
        // Arrange
        var id = "Invalid Id";
        
        // Act
        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.GetProductAsync(id));
    }
    
    [Test]
    public async Task AddProductToCatalogSuccess()
    {
        // Arrange
        var name = "Test Product";
        var manufacturer = "Test Manufacturer";
        var description = "Test Description";
        var price = (uint) 100;
        
        // Act
        var result = await _service.CreateProductAsync(name, description, manufacturer, price);
        
        // Assert
        _mockDb.Verify(d => d.Create(result), Times.Once);
        ClassicAssert.AreEqual(name, result.Name);
        Assert.That(manufacturer == result.Manufacturer, "Manufacturer is equal");
    }

    [Test]
    public async Task AddProductToCatalogObject()
    {
        // Arrange
        var product = new Product()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description",
            Price = 100
        };
        
        // Act
        var result = await _service.CreateProductAsync(product);
        
        // Assert
        _mockDb.Verify(d => d.Create(result), Times.Once);
        ClassicAssert.AreEqual(product.Name, result.Name);
        Assert.That(product.Manufacturer == result.Manufacturer, "Manufacturer is equal");
    }
    
    [Test]
    public async Task AddProductToCatalogDuplicate()
    {
        // Arrange
        var name = "Test Product";
        var manufacturer = "Test Manufacturer";
        var description = "Test Description";
        uint price = 100;
        
        var product = new Product()
        {
            Manufacturer = manufacturer,
            Description = description,
            Price = price
        };
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        
        // Act
        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.CreateProductAsync(name, description, manufacturer, price));
    }
    
    
    [TestCase(null)]
    [TestCase("")]
    public async Task AddProductToCatalogFailureName(string name)
    {
        // Arrange
        var manufacturer = "Test Manufacturer";
        var description = "Test Description";
        uint price = 100;
        
        // Act
        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.CreateProductAsync(name, description, manufacturer, price));
    }
}