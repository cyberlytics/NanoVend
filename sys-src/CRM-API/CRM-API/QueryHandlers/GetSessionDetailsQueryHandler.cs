using CRM_API.Aggregates.UserAggregates;
using CRM_API.EntityFramework;
using CRM_API.Queries;

namespace CRM_API.QueryHandlers;

/// <summary>
/// Get Session Details Query Handler
/// </summary>
public interface IGetSessionDetailsQueryHandler
{
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    Task<LoginSession> Handle(GetSessionDetailsQuery query);
}

/// <summary>
/// Get Session Details Query Handler
/// </summary>
public class GetSessionDetailsQueryHandler : IGetSessionDetailsQueryHandler
{
    
    private readonly UserOrm _userService;
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="userService"></param>
    public GetSessionDetailsQueryHandler(UserOrm userService){
        _userService = userService;
    }
    
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    public async Task<LoginSession> Handle(GetSessionDetailsQuery query)
    {
        return await _userService.GetSessionById(query.SessionId);
    }
    
}