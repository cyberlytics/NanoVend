using System.ComponentModel.DataAnnotations;

namespace CRM_API.Aggregates.AddressAggregates;

public class Address
{
    private Guid _id;
    
    private Guid _userId;
    
    private ShippingAddress _shippingAddress = null!;
    
    private BillingAddress _billingAddress = null!;
    
    private DateTime _createdAt;

    private DateTime _updatedAt;
    
    public Address()
    {
    }

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userId"></param>
    /// <param name="shippingAddress"></param>
    /// <param name="billingAddress"></param>
    /// <param name="createdAt"></param>
    /// <param name="updatedAt"></param>
    public Address(Guid id, Guid userId, ShippingAddress shippingAddress, BillingAddress billingAddress, DateTime createdAt, DateTime updatedAt)
    {
        _id = id;
        _userId = userId;
        _shippingAddress = shippingAddress;
        _billingAddress = billingAddress;
        _createdAt = createdAt;
        _updatedAt = updatedAt;
    }

    public Guid Id
    {
        get { return _id; }
        init { _id = value; }
    }
    
    public Guid UserId
    {
        get { return _userId; }
        init { _userId = value; }
    }
    
    public ShippingAddress ShippingAddress 
    {
        get
        {
            return _shippingAddress;
        }
        set
        {
            _shippingAddress = value;
        }
    }
    
    public BillingAddress BillingAddress 
    {
        get
        {
            return _billingAddress;
        }
        set
        {
            _billingAddress = value;
        }
    }
    
    public DateTime CreatedAt 
    {
        get
        {
            return _createdAt;
        }
        set
        {
            _createdAt = value;
        }
    }
    
    public DateTime UpdatedAt 
    {
        get
        {
            return _updatedAt;
        }
        set
        {
            _updatedAt = value;
        }
    }
}