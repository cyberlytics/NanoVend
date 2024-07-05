using CRM_API.Aggregates.UserAggregates;

namespace CRM_API.Services;

/// <summary>
/// Login Service
/// </summary>
public class LoginService
{
    /// <summary>
    /// Login
    /// </summary>
    /// <param name="users"></param>
    /// <param name="password"></param>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public virtual LoginSession Login(List<User> users, string password, Guid sessionId)
    {
        if (users.Count == 0)
        {
            throw new ArgumentException("E-Mail Address does not exist");
        }
        var user = users.First();
        LoginSession session = null!;
        if (user.Password == password)
        {
            session = new LoginSession(user.Id, user.UserRole, sessionId);
        }
        else
        {
            throw new ArgumentException("Password is incorrect");
        }
        

        return session;
    }
}