using OrderProcessingAPI.Api.Catalogue.Models;

namespace OrderProcessingAPI.Api.Catalogue;

public interface ICatalogueApiClient
{
    Task<Product> GetProductDetails(string productId);
    Task<Dictionary<string, decimal>> GetProductPrices(IEnumerable<string> productIds);
    Task<List<Product>> GetProductDetailsForIds(IEnumerable<string> productIds);
}