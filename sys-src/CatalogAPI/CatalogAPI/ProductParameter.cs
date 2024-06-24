namespace CatalogAPI;

public class ProductParameter 
{
    public uint? MinPrice { get; set; }
    public uint? MaxPrice { get; set; }
    public string? Manufacturer { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool? Listed { get; set; }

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