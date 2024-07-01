namespace OrderProcessingAPI.Models.Dtos;

/// <summary>
/// Dto for showing detailed information about an order
/// </summary>
public class OrderDetailDto
{
    public string? OrderId { get; set; }
    public string? UserId { get; set; }
    public List<ProductDetailDto>? Items { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal TotalPrice { get; set; }
}