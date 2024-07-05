using CRM_API.Aggregates.UserAggregates;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;
using CRM_API.Queries;

namespace CRM_API.QueryHandlers;

/// <summary>
/// Get Address Query Handler
/// </summary>
public interface IGetAddressQueryHandler
{
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    Task<List<GetAddressDto>> handle(GetAddressQuery query);
}

/// <summary>
/// Get Address Query Handler
/// </summary>
public class GetAddressQueryHandler : IGetAddressQueryHandler
{
    private readonly AddressOrm _addressService;
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="addressService"></param>
    public GetAddressQueryHandler(AddressOrm addressService)
    {
        _addressService = addressService;
    }
    
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    public async Task<List<GetAddressDto>> handle(GetAddressQuery query)
    {
        return await _addressService.GetAddress(query.UserId);
    }
}