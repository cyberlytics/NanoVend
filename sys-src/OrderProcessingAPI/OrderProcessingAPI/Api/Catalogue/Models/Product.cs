namespace OrderProcessingAPI.Api.Catalogue.Models;

public class Product
{
    public required string Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Manufacturer { get; set; }
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public DateTime ListedSince { get; set; }
    public bool Listed { get; set; }
    public int Stock { get; set; }
    public DateTime LastModified { get; set; }
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Weight { get; set; }
}