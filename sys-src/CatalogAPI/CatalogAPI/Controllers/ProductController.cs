using Microsoft.AspNetCore.Mvc;
using CatalogAPI.Models;
using CatalogAPI.Service;
using System.Text.Json;

namespace CatalogAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductService> _logger;
    private ProductService _productService;

    public ProductController(ILogger<ProductService> logger)
    {
        _logger = logger;
        _productService = new ProductService(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    }
    
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<List<Product>> Get([FromQuery] string? name = null, [FromQuery] int? price = null, [FromQuery] string? manufacturer = null)
    {
        return await _productService.GetProductsAsync(name, manufacturer, price);
    }
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Post([FromBody] Product product)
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
            return CreatedAtAction(nameof(Post), newProduct);
        }
        catch (Exception e)
        {
            if(e is InvalidOperationException || e is ObjectDisposedException || e is JsonException)
            {
                return BadRequest();
            }
            throw;
        }
    }
}
