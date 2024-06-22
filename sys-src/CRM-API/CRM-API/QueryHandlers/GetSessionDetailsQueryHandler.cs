using CRM_API.EntityFramework;
using CRM_API.Queries;
using NV_CRM_Service.Aggregates;

namespace CRM_API.QueryHandlers;

public interface IGetSessionDetailsQueryHandler
{
    Task<LoginSession> Handle(GetSessionDetailsQuery query);
}

public class GetSessionDetailsQueryHandler : IGetSessionDetailsQueryHandler
{
    
    private readonly UserOrm _userService;
    public GetSessionDetailsQueryHandler(UserOrm userService){
        _userService = userService;
    }
    
    public async Task<LoginSession> Handle(GetSessionDetailsQuery query)
    {
        return await _userService.GetSessionById(query.SessionId);
    }
    
}