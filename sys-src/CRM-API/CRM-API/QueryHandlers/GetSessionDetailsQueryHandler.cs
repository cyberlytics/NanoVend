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
    
    private readonly UserORM _userService;
    public GetSessionDetailsQueryHandler() {
        _userService = new UserORM(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    }
    
    public async Task<LoginSession> Handle(GetSessionDetailsQuery query)
    {
        return _userService.GetSessionById(query.sessionId);
    }
    
}