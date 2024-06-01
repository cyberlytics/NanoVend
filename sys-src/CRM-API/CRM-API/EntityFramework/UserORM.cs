using NV_CRM_Service.Aggregates;
using MongoDB.Driver;
using NV_CRM_Service.Commands;

namespace CRM_API.EntityFramework;

public class UserORM
{
    private readonly IMongoCollection<User> _users;

    public UserORM(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _users = database.GetCollection<User>(config.GetSection("DBConnection:UserCollectionName").Value);
    }
    
    public Task<List<User>> GetByEmail(string eMail)
    {
        return _users.Find(user => user.EMailAddress == eMail).ToListAsync();
    }
    
    
    public User CreateUserORM(CreateUserCommand command)
    {
        var user = new User()
        {
            Id = command.Id,
            FirstName = command.Dto.FirstName,
            LastName = command.Dto.LastName,
            EMailAddress = command.Dto.EMailAddress,
            Password = command.Dto.Password,
            PhoneNumber = command.Dto.PhoneNumber,
            CreatedAt = DateTime.Now,
        };
        _users.InsertOne(user);
        return user;
    }



}