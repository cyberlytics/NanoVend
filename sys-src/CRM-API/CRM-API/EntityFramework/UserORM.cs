using CRM_API.Aggregates.UserAggregates;
using CRM_API.Commands;
using MongoDB.Driver;

namespace CRM_API.EntityFramework;

/// <summary>
/// User ORM
/// </summary>
public class UserOrm
{
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<LoginSession> _sessions;

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="config"></param>
    public UserOrm(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _users = database.GetCollection<User>(config.GetSection("DBConnection:UserCollectionName").Value);
        _sessions = database.GetCollection<LoginSession>(config.GetSection("DBConnection:SessionCollectionName").Value);
    }
    
    /// <summary>
    /// Get User by E-Mail
    /// </summary>
    /// <param name="eMail"></param>
    /// <returns></returns>
    public virtual async Task<List<User>> GetByEmail(string eMail)
    {
        return await _users.Find(user => user.EMailAddress == eMail).ToListAsync();
    }
    
    
    /// <summary>
    /// Create User
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public virtual async Task<User> CreateUserOrm(CreateUserCommand command)
    {
        var user = new User(command.Id,command.Dto.FirstName, command.Dto.LastName, command.Dto.EMailAddress, command.Dto.Password, command.Dto.PhoneNumber);
        await _users.InsertOneAsync(user);
        return user;
    }

    /// <summary>
    /// Create Session
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="sessionId"></param>
    /// <param name="role"></param>
    /// <returns></returns>
    public virtual async Task<LoginSession> CreateSession(Guid userId, Guid sessionId, User.Role role)
    {
        var session = new LoginSession()
        {
            UserId = userId,
            Id = sessionId,
            Role = role
        };
        await _sessions.InsertOneAsync(session);
        return session;
    }
    
    /// <summary>
    /// Create Session
    /// </summary>
    /// <param name="session"></param>
    /// <returns></returns>
    public virtual async Task<LoginSession> CreateSession(LoginSession session)
    {
        await _sessions.InsertOneAsync(session);
        return session;
    }
    
    /// <summary>
    /// Get Session by Id
    /// </summary>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    public virtual async Task<LoginSession> GetSessionById(Guid sessionId)
    {
        return await _sessions.Find(session => session.Id == sessionId).FirstOrDefaultAsync();
    }
}