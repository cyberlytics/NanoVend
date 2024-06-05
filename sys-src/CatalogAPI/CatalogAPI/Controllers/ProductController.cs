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
    public IEnumerable<Product> Get([FromQuery] string? name = null, [FromQuery] int? price = null, [FromQuery] int? productId = null, [FromQuery] string? manufacturer = null)
    {
        return _productService.Get(name, manufacturer, price, productId);
    }
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Post([FromBody] JsonDocument product)
    {
        JsonElement root = product.RootElement;
        Product newProduct;
        if(!root.TryGetProperty("name", out JsonElement nameElement)|| nameElement.ValueKind != JsonValueKind.String)
        {
            return BadRequest();
        }
        if(!root.TryGetProperty("price", out JsonElement priceElement) || priceElement.ValueKind != JsonValueKind.Number)
        {
            return BadRequest();
        }
        if(root.TryGetProperty("description", out JsonElement descriptionElement) && descriptionElement.ValueKind != JsonValueKind.String)
        {
            descriptionElement = default;
        }
        if(root.TryGetProperty("manufacturer", out JsonElement manufacturerElement) && manufacturerElement.ValueKind != JsonValueKind.String)
        {
            manufacturerElement = default;
        }
        try
        {
            newProduct = _productService.Create(
                name: nameElement.GetString() ?? string.Empty,
                description: descriptionElement.GetString(),
                manufacturer: manufacturerElement.GetString(),
                price: root.GetProperty("price").GetInt32()
                );
        }
        catch (InvalidOperationException e)
        {
            return Conflict(e.Message);
        }
        try
        {
            return CreatedAtAction(nameof(Get), newProduct);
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
