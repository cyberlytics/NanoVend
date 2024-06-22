using NV_CRM_Service.Aggregates;
using MongoDB.Driver;
using NV_CRM_Service.Commands;

namespace CRM_API.EntityFramework;

public class UserOrm
{
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<LoginSession> _sessions;

    public UserOrm(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _users = database.GetCollection<User>(config.GetSection("DBConnection:UserCollectionName").Value);
        _sessions = database.GetCollection<LoginSession>(config.GetSection("DBConnection:SessionCollectionName").Value);
    }
    
    public virtual List<User> GetByEmail(string eMail)
    {
        return _users.Find(user => user.EMailAddress == eMail).ToList();
    }
    
    
    public virtual User CreateUserOrm(CreateUserCommand command)
    {
        var user = new User()
        {
            Id = command.Id,
            FirstName = command.Dto.FirstName,
            LastName = command.Dto.LastName,
            EMailAddress = command.Dto.EMailAddress,
            Password = command.Dto.Password,
            PhoneNumber = command.Dto.PhoneNumber
        };
        _users.InsertOne(user);
        return user;
    }

    public virtual LoginSession CreateSession(Guid userId, Guid sessionId, User.Role role)
    {
        var session = new LoginSession()
        {
            UserId = userId,
            Id = sessionId,
            Role = role
        };
        _sessions.InsertOne(session);
        return session;
    }
    
    public virtual LoginSession CreateSession(LoginSession session)
    {
        _sessions.InsertOne(session);
        return session;
    }
    
    public virtual async Task<LoginSession> GetSessionById(Guid sessionId)
    {
        return await _sessions.Find(session => session.Id == sessionId).FirstOrDefaultAsync();
    }
}