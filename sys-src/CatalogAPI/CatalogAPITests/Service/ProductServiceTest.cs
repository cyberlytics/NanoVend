using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CatalogAPI;
using CatalogAPI.DBLayer;
using CatalogAPI.Service;
using NUnit.Framework;
using CatalogAPI.Models;
using CatalogAPI.Parameters;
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
    public void GetProductFailure()
    {
        // Arrange
        var id = "Invalid Id";
        
        // Act
        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.GetProductAsync(id));
    }
    
    [Test]
    public async Task GetProductByParameterSuccess()
    {
        // Arrange
        var product = new Product()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description",
            Category = "Test Category",
            Listed = true,
            Price = 100
        };
        
        var productParameters = new ProductSearchParameter()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Category = "Test Category",
            Description = "Test Description",
            Listed = true,
            MinPrice = 50,
            MaxPrice = 150
        };
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        
        // Act
        var result = await _service.GetProductsAsync(productParameters);
        
        // Assert
        _mockDb.Verify(d => d.Get(It.IsAny<FilterDefinition<Product>>()), Times.Once);
        Assert.That(product.Name == result[0].Name, "Name is equal");
        Assert.That(product.Manufacturer == result[0].Manufacturer, "Manufacturer is equal");
    }
    
    [Test]
    public void GetProductByParameterFailure()
    {
        // Arrange
        var productParameters = new ProductSearchParameter()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            MinPrice = 100,
            MaxPrice = 50
        };
        
        // Act
        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.GetProductsAsync(productParameters));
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
    public void AddProductToCatalogObjectExists()
    {
        //Arrange
        var product = new Product()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description",
            Price = 100
        };
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        
        //Act
        //Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.CreateProductAsync(product));
    }
    
    [Test]
    public async Task RemoveProductFromCatalogSuccess()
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
        
        var mockDeleteResult = new Mock<DeleteResult>();
        mockDeleteResult.Setup(d => d.DeletedCount).Returns(1);
        mockDeleteResult.Setup(d => d.IsAcknowledged).Returns(true);
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        _mockDb.Setup(db => db.Delete(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(mockDeleteResult.Object));
        
        // Act
        var result = await _service.RemoveProductAsync(id.ToString());
        
        // Assert
        _mockDb.Verify(d => d.Delete(It.IsAny<FilterDefinition<Product>>()), Times.Once);
        Assert.That(result, Is.True);
    }
    
    [Test]
    public void RemoveProductFromCatalogProductNotFound()
    {
        // Arrange
        var id = ObjectId.GenerateNewId();
        
        var mockDeleteResult = new Mock<DeleteResult>();
        mockDeleteResult.Setup(d => d.DeletedCount).Returns(1);
        mockDeleteResult.Setup(d => d.IsAcknowledged).Returns(true);
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product>()));
        _mockDb.Setup(db => db.Delete(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(mockDeleteResult.Object));
        
        // Act
        // Assert
        _mockDb.Verify(d => d.Delete(It.IsAny<FilterDefinition<Product>>()), Times.Never);
        Assert.ThrowsAsync<KeyNotFoundException>(async () => await _service.RemoveProductAsync(id.ToString()));
    }
    
    [Test]
    public async Task RemoveProductFromCatalogProductDeleteUnsuccessful()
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
        
        var mockDeleteResult = new Mock<DeleteResult>();
        mockDeleteResult.Setup(d => d.DeletedCount).Returns(0);
        mockDeleteResult.Setup(d => d.IsAcknowledged).Returns(false);
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        _mockDb.Setup(db => db.Delete(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(mockDeleteResult.Object));
        
        // Act
        var result = await _service.RemoveProductAsync(id.ToString());
        
        // Assert
        _mockDb.Verify(d => d.Delete(It.IsAny<FilterDefinition<Product>>()), Times.Once);
        Assert.That(result,Is.False);
    }
    
    [Test]
    public void UpdateProductInCatalogSuccess()
    {
        // Arrange
        var productUpdate = new ProductUpdateParameter()
        {
            Price = 50
        };
        var originalProduct = new Product()
        {
            Name = "Test Product",
            Price = 100
        };
        var id = ObjectId.GenerateNewId();
        
        var mockUpdateResult = new Mock<UpdateResult>();
        mockUpdateResult.Setup(u => u.ModifiedCount).Returns(1);
        mockUpdateResult.Setup(u => u.IsAcknowledged).Returns(true);
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {originalProduct}));
        _mockDb.Setup(db => db.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()))
            .Returns(Task.FromResult(mockUpdateResult.Object));
        
        // Act
        var result = _service.UpdateProductAsync(id.ToString(), productUpdate);
        
        // Assert
        _mockDb.Verify(d => d.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()), Times.Once);
        Assert.That(result.Result == originalProduct, "Product is equal");
    }
    
    [Test]
    public void UpdateProductInCatalogProductNotFound()
    {
        // Arrange
        var productUpdate = new ProductUpdateParameter()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description"
        };
        var product = new Product()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description",
            Price = 100
        };
        var id = ObjectId.GenerateNewId();
        
        var mockUpdateResult = new Mock<UpdateResult>();
        mockUpdateResult.Setup(u => u.ModifiedCount).Returns(0);
        mockUpdateResult.Setup(u => u.IsAcknowledged).Returns(false);
        
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product>(){product}));
        _mockDb.Setup(db => db.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()));
        
        // Act
        // Assert
        _mockDb.Verify(d => d.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()), Times.Never);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.UpdateProductAsync(id.ToString(), productUpdate));
    }

    [Test]
    public void UpdateStock_Success()
    {
        //Arrange
        var product = new Product()
        {
            Name = "Test Product",
            Manufacturer = "Test Manufacturer",
            Description = "Test Description",
            Price = 100,
            Stock = 10
        };
        var id = ObjectId.GenerateNewId();
        uint newStock = 20;
        var mockUpdateResult = new Mock<UpdateResult>();
        mockUpdateResult.Setup(u => u.ModifiedCount).Returns(1);
        mockUpdateResult.Setup(u => u.IsAcknowledged).Returns(true);
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product> {product}));
        _mockDb.Setup(db => db.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()).Result)
            .Returns(mockUpdateResult.Object);

        //Act
        var result = _service.UpdateStockAsync(id.ToString(), newStock);
        
        //Assert
        _mockDb.Verify(d => d.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()), Times.Once);
        Assert.That(result.Result, Is.True);
    }
    
    [Test]
    public async Task UpdateStock_ProductNotFound()
    {
        //Arrange
        var id = ObjectId.GenerateNewId();
        uint newStock = 20;
        var mockUpdateResult = new Mock<UpdateResult>();
        mockUpdateResult.Setup(u => u.ModifiedCount).Returns(0);
        mockUpdateResult.Setup(u => u.IsAcknowledged).Returns(false);
        _mockDb.Setup(db => db.Get(It.IsAny<FilterDefinition<Product>>()))
            .Returns(Task.FromResult(new List<Product>()));
        _mockDb.Setup(db => db.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()).Result)
            .Returns(mockUpdateResult.Object);

        //Act
        var result = await _service.UpdateStockAsync(id.ToString(), newStock);
        //Assert
        _mockDb.Verify(d => d.Update(It.IsAny<FilterDefinition<Product>>(), It.IsAny<UpdateDefinition<Product>>()), Times.Once);
        Assert.That(result, Is.False);
    }
}