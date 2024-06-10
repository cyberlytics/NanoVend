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

    
    [HttpGet("{id}")]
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
    
    [HttpPost]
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
}
