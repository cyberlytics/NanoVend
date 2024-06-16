using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CatalogAPI;
using CatalogAPI.Controllers;
using CatalogAPI.Models;
using CatalogAPI.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Moq;
using NUnit.Framework;

namespace CatalogAPITests.Controller;

[TestFixture]
[TestOf(typeof(ProductController))]
public class ProductControllerTest
{
    private Mock<IDbLayer> _mockDbLayer;
    private Mock<IProductService> _mockProductService;
    private Mock<ILogger<ProductService>> _mockLogger;
    private ProductController _productController;
    
    [SetUp]
    public void Setup()
    {
        _mockDbLayer = new Mock<IDbLayer>();
        _mockProductService = new Mock<IProductService>();
        _mockLogger = new Mock<ILogger<ProductService>>();
        _productController = new ProductController(_mockLogger.Object, _mockProductService.Object);
    }
    
    [Test]
    public async Task AddProduct_ReturnsSuccessful()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockDbLayer.Setup(x => x.Get(It.IsAny<FilterDefinition<Product>>())).ReturnsAsync(new List<Product>());
        _mockDbLayer.Setup(x => x.Create(It.IsAny<Product>())).ReturnsAsync(expectedProduct);
        _mockProductService.Setup(x => x.CreateProductAsync(It.IsAny<Product>())).ReturnsAsync(expectedProduct);
        
        
        // Act
        var result = await _productController.AddProduct(expectedProduct);
        
        // Assert
        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = (CreatedAtActionResult) result;
        Assert.That(createdResult.Value, Is.EqualTo(expectedProduct));
        Assert.Multiple(() =>
            {
                Assert.That(createdResult.StatusCode, Is.EqualTo(201));
                Assert.That(createdResult.ActionName, Is.EqualTo(nameof(ProductController.AddProduct)));
            }
            );
    }
    
    [Test]
    public async Task AddProduct_ReturnsDuplicate()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockDbLayer.Setup(x => x.Get(It.IsAny<FilterDefinition<Product>>())).ReturnsAsync(new List<Product>(){expectedProduct});
        _mockDbLayer.Setup(x => x.Create(It.IsAny<Product>())).ThrowsAsync(new InvalidOperationException("Product already exists"));
        _mockProductService.Setup(x => x.CreateProductAsync(It.IsAny<Product>())).ThrowsAsync(new InvalidOperationException("Product already exists"));
        // Act
        var result = await _productController.AddProduct(expectedProduct);
        
        // Assert
        Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
        var conflictResult = (ConflictObjectResult) result;
        Assert.That(conflictResult.Value, Is.EqualTo("Product already exists"));
        Assert.That(conflictResult.StatusCode, Is.EqualTo(409));
    }

    [Test]
    public async Task GetProduct_ReturnsNotFound()
    {
        // Arrange
        _mockProductService.Setup(x => x.GetProductAsync(It.IsAny<string>())).ThrowsAsync(new InvalidOperationException("Product not found"));
        //_mockDbLayer.Setup(x => x.Get(It.IsAny<string>())).ReturnsAsync(null);
        
        // Act
        var result = await _productController.GetProduct("1");
        
        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetProductById_Success()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockProductService.Setup(x => x.GetProductAsync(It.IsAny<string>())).ReturnsAsync(expectedProduct);
        
        // Act
        var result = await _productController.GetProduct("1");
        var okResult = (OkObjectResult) result;
        
        // Assert
        Assert.That(okResult.Value, Is.EqualTo(expectedProduct));
    }
    
    [Test]
    public async Task GetProductByFilter_Success()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        var expectedProducts = new List<Product>(){expectedProduct};
        _mockProductService.Setup(x => x.GetProductsAsync(It.IsAny<ProductParameter>())).ReturnsAsync(expectedProducts);
        
        // Act
        var result = await _productController.Get(new ProductParameter(){Category = "Test Category",Listed = true, Manufacturer = "Test Manufacturer", MaxPrice = 100, MinPrice = 50, Name = "Test Product"});
        var okResult = (OkObjectResult) result;
        
        // Assert
        Assert.That(okResult.Value, Is.EqualTo(expectedProducts));
    }
    //TODO: Add tests for UpdateProduct and RemoveProduct
}