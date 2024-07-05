using CRM_API.Aggregates.UserAggregates;

namespace CRM_API.Queries;

/// <summary>
/// Get Address Query
/// </summary>
public class GetAddressQuery
{
    /// <summary>
    /// Default Constructor
    /// </summary>
    /// <param name="loginSession">logon session</param>
    public GetAddressQuery(LoginSession loginSession)
    {
        UserId = loginSession.UserId;
    }

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; init; }
    
    
}