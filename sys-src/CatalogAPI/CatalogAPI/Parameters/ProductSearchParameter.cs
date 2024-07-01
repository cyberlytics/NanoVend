namespace CatalogAPI.Parameters;
/// <summary>
/// Used to generate a filter definition for searching products
/// </summary>
public class ProductSearchParameter 
{
    public uint? MinPrice { get; init; }
    public uint? MaxPrice { get; init; }
    public string? Manufacturer { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Category { get; init; }
    public bool? Listed { get; init; }

    public bool IsValidPriceRange()
    {
        if((MinPrice == null || MinPrice == 0) && (MaxPrice == null || MaxPrice == 0))
        {
            return true;
        }
        if(MaxPrice == 0)
        {
            return true;
        }
        return MinPrice <= MaxPrice;
    }
}