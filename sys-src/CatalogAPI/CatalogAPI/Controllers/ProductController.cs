using System.Net;
using Microsoft.AspNetCore.Mvc;
using CatalogAPI.Models;
using CatalogAPI.Service;

namespace CatalogAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductService> _logger;
    private readonly IProductService _productService;
    
    public ProductController(ILogger<ProductService> logger, IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }
    
    [HttpGet]
    [Route("Query/Filtered")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get([FromQuery] ProductParameter productParameters)
    {
        _logger.LogInformation("Listed: "+productParameters.Listed.ToString()+"\n"+"minPrice: "+productParameters.MinPrice.ToString()+"\n"+"maxPrice: "+productParameters.MaxPrice.ToString()+"\n"+"Name: "+productParameters.Name+"\n"+"Manufacturer: "+productParameters.Manufacturer+"\n"+"Category: "+productParameters.Category+"\n");
        try
        {
            var results = await _productService.GetProductsAsync(productParameters);
            return Ok(results);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error getting products");
            return BadRequest(e.Message); 
        }
    }

    
    [HttpGet("Query/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(string id)
    {
        try
        {
            var product = await _productService.GetProductAsync(id);
            return Ok(product);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error getting product");
            return NotFound(e.Message);
        }
    }
    
    [HttpGet]
    [Route("Query/All")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllProducts()
    {
        try
        {
            var results = await _productService.GetProductsAsync(new ProductParameter());
            return Ok(results);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error getting products");
            return NotFound(e.Message);
        }
    }
    
    [HttpPost("New")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddProduct([FromBody] Product product)
    {
        Product newProduct;
        try
        {
            newProduct = await _productService.CreateProductAsync(product);
        }
        catch (InvalidOperationException e)
        {
            return Conflict(e.Message);
        }
        try
        {
            return CreatedAtAction(nameof(AddProduct), newProduct);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error creating product");
            return BadRequest(e.Message);
        }
    }
    
    [HttpDelete("Remove/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveProduct(string id)
    {
        try
        {
            var result = await _productService.RemoveProductAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error removing product");
            return NotFound(e.Message);
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpPut("Update/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(string id, [FromBody] ProductUpdateParameter productUpdate)
    {
        try
        {
            var result = await _productService.UpdateProductAsync(id, productUpdate);
            return Ok(result);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error updating product");
            return NotFound(e.Message);
        }
    }
    
    [HttpPut("Update/Stock/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStock(string id, [FromBody] uint newStock)
    {
        try
        {
            var result = await _productService.UpdateStockAsync(id, newStock);
            return Ok(result);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error updating stock");
            return NotFound(e.Message);
        }
    }
}
