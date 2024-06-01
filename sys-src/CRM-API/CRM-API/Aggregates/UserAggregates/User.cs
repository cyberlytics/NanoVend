using System.Runtime.InteropServices.JavaScript;

namespace NV_CRM_Service.Aggregates;

public class User
{
    private Guid id;
    private string firstName;
    private string lastName;
    private string eMailAddress;
    private string password;
    private string phoneNumber;
    private DateTime createdAt;
    private DateTime modifiedAt;

    public Guid Id
    {
        get
        {
            return id;
        }
        set
        {
            id = value;
        }
    }

    public string FirstName
    {
        get
        {
            return firstName;
        }
        set
        {
            firstName = value;
        }
    }
    
    public string LastName
    {
        get
        {
            return lastName;
        }
        set
        {
            lastName = value;
        }
    }

    public string EMailAddress
    {
        get
        {
            return eMailAddress;
        }
        set
        {
            //TODO: Validation necessary
            eMailAddress = value;
        }
    }

    public string Password
    {
        get
        {
            return password;
        }
        set
        {
            password = value;
        }
    }

    public string PhoneNumber
    {
        get
        {
            return phoneNumber;
        }
        set
        {
            phoneNumber = value;
        }
    }

    public DateTime CreatedAt
    {
        get
        {
            return createdAt;
        }
        set
        {
            if (createdAt == null)
            {
                createdAt = value;
            }
        }
    }

    public DateTime ModifiedAt
    {
        get
        {
            return modifiedAt;
        }

        set
        {
            modifiedAt = value;
        }
    }
}