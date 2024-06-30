namespace OrderProcessingAPI.Models.Dtos;

/// <summary>
/// Dto for showing detailed information about a product in an order
/// </summary>
public class ProductDetailDto
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}