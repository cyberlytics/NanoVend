using System.ComponentModel.DataAnnotations;
using CatalogAPI.Api.CRM;
using Microsoft.AspNetCore.Mvc;
using CatalogAPI.Models;
using CatalogAPI.Parameters;
using CatalogAPI.Service;

namespace CatalogAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductService> _logger;
    private readonly IProductService _productService;
    private readonly ICrmApiClient _crmApiClient;
    
    public ProductController(ILogger<ProductService> logger, IProductService productService, ICrmApiClient crmApiClient)
    {
        _logger = logger;
        _productService = productService;
        _crmApiClient = crmApiClient;
    }
    /// <summary>
    /// Get a list of products that match the given filters
    /// </summary>
    /// <param name="productParameters">The filters to be matched</param>
    /// <returns>The products which match the given filters</returns>
    [HttpGet]
    [Route("Query/Filtered")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get([FromQuery] ProductSearchParameter productParameters)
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
    /// <summary>
    /// Gets one product by its id
    /// </summary>
    /// <param name="id">The id to be matched</param>
    /// <returns>The product matching the given id</returns>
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
    /// <summary>
    /// Gets all products from the database
    /// </summary>
    /// <returns>All products form the database</returns>
    [HttpGet]
    [Route("Query/All")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllProducts()
    {
        try
        {
            var results = await _productService.GetProductsAsync(new ProductSearchParameter());
            return Ok(results);
        }
        catch (InvalidOperationException e)
        {
            _logger.LogError(e, "Error getting products");
            return NotFound(e.Message);
        }
    }
    /// <summary>
    /// Adds a new product to the database
    /// </summary>
    /// <param name="product">The new product to be saved</param>
    /// <param name="authentication">Session-Id to authenticate the user</param>
    /// <returns>The new product if successful, a corresponding status code if not</returns>
    [HttpPost("New")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddProduct([FromBody] Product product, [Required] Guid authentication)
    {
        // Check if the user is authorized to perform this action
        var userRole = await _crmApiClient.GetRole(authentication.ToString());
        if (userRole != (int) Role.Seller && userRole != (int) Role.Administrator)
        {
            return Unauthorized("User is not authorized to perform this Action");
        }
        Product newProduct;
        try
        {
            newProduct = await _productService.CreateProductAsync(product);
        }
        catch (InvalidOperationException e)
        {
            return Conflict(e.Message);
        }
        return CreatedAtAction(nameof(AddProduct), newProduct);
        
    }
    /// <summary>
    /// Removes a product by its id
    /// </summary>
    /// <param name="id">Id of the product to be deleted</param>
    /// <param name="authentication">Session-Id to authenticate the user</param>
    /// <returns>A status code corresponding to outcome of the request</returns>
    [HttpDelete("Remove/{id}")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveProduct(string id, [Required] Guid authentication)
    {
        var userRole = await _crmApiClient.GetRole(authentication.ToString());
        if (userRole != (int) Role.Seller && userRole != (int) Role.Administrator)
        {
            return Unauthorized("User is not authorized to perform this Action");
        }
        try
        {
            var result = await _productService.RemoveProductAsync(id);
            if (result) return Accepted();
            return BadRequest();
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    /// <summary>
    /// Updates one product by its id
    /// </summary>
    /// <param name="id">Id of the product to be updated</param>
    /// <param name="productUpdate">The definition of the update</param>
    /// <param name="authentication">Session-Id to authenticate the user</param>
    /// <returns>The new product if successful, a corresponding status code if not</returns>
    [HttpPut("Update/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(string id, [FromBody] ProductUpdateParameter productUpdate, [Required] Guid authentication)
    {
        // Check if the user is authorized to perform this action
        var userRole = await _crmApiClient.GetRole(authentication.ToString());
        if (userRole != (int) Role.Seller && userRole != (int) Role.Administrator)
        {
            return Unauthorized("User is not authorized to perform this Action");
        }
        _logger.LogInformation(productUpdate.ToString());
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
    /// <summary>
    /// Updates the stock of one product by its id
    /// </summary>
    /// <param name="id">Id of the product to be updated</param>
    /// <param name="newStock">New amount in stock</param>
    /// <param name="authentication">Session-Id to authenticate the user</param>
    /// <returns>The new product if successful, a corresponding status code if not</returns>
    [HttpPut("Update/Stock/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStock(string id, [FromBody] uint newStock, [Required] Guid authentication)
    {
        var userRole = await _crmApiClient.GetRole(authentication.ToString());
        if (userRole != (int) Role.Seller && userRole != (int) Role.Administrator)
        {
            return Unauthorized("User is not authorized to perform this Action");
        }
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
