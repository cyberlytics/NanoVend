using System.Text.RegularExpressions;

namespace CRM_API.Aggregates.UserAggregates;

/// <summary>
/// User Aggregate
/// </summary>
public class User
{
    /// <summary>
    /// Role of the User
    /// </summary>
    public enum Role
    {
        /// <summary>
        /// User Role
        /// </summary>
        User,
        /// <summary>
        /// Seller Role
        /// </summary>
        Seller,
        /// <summary>
        /// Administrator Role
        /// </summary>
        Administrator
    }
        

    private Guid _id;
    private string _firstName;
    private string _lastName;
    private string _eMailAddress;
    private string _password;
    private string _phoneNumber;
    private Role _role;
    private DateTime _createdAt;
    private DateTime _modifiedAt;

    /// <summary>
    /// User Id
    /// </summary>
    public Guid Id
    {
        get
        {
            return _id;
        }
        set
        {
            _id = value;
        }
    }

    /// <summary>
    /// First Name of the User
    /// </summary>
    public string FirstName
    {
        get
        {
            return _firstName;
        }
        set
        {
            _firstName = value;
        }
    }
    
    /// <summary>
    /// Last Name of the User
    /// </summary>
    public string LastName
    {
        get
        {
            return _lastName;
        }
        set
        {
            _lastName = value;
        }
    }

    /// <summary>
    /// E-Mail Address of the User
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    public string EMailAddress
    {
        get
        {
            return _eMailAddress;
        }
        set
        {
            if (Regex.IsMatch(value, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
            {
                _eMailAddress = value;
            }
            else
            {
                throw new ArgumentException("Invalid E-Mail Address");
            }
        }
    }

    /// <summary>
    /// Password of the User
    /// </summary>
    public string Password
    {
        get
        {
            return _password;
        }
        set
        {
            _password = value;
        }
    }

    /// <summary>
    /// Phone Number of the User
    /// </summary>
    public string PhoneNumber
    {
        get
        {
            return _phoneNumber;
        }
        set
        {
            _phoneNumber = value;
        }
    }

    /// <summary>
    /// Role of the User
    /// </summary>
    public Role UserRole
    {
        get
        {
            return _role;
        }
        set
        {
            _role = value;
        }
    }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTime CreatedAt
    {
        get
        {
            return _createdAt;
        }
        set
        {
            if (_createdAt == DateTime.MinValue)
            {
                _createdAt = value;
            }
        }
    }

    /// <summary>
    /// Modified At
    /// </summary>
    public DateTime ModifiedAt
    {
        get
        {
            return _modifiedAt;
        }

        set
        {
            _modifiedAt = value;
        }
    }

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    /// <param name="eMailAddress"></param>
    /// <param name="password"></param>
    /// <param name="phoneNumber"></param>
    public User(Guid id, string firstName, string lastName, string eMailAddress, string password, string phoneNumber)
    {
        Id = id;
        _firstName = firstName;
        _lastName = lastName;
        _eMailAddress = eMailAddress;
        _password = password;
        _phoneNumber = phoneNumber;
        CreatedAt = DateTime.Now;
        UserRole = Role.User;
    }
}