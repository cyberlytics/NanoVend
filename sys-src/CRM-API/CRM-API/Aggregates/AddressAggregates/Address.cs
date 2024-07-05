using System.ComponentModel.DataAnnotations;

namespace CRM_API.Aggregates.AddressAggregates;

/// <summary>
/// Address Aggregate
/// </summary>
public class Address
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userId"></param>
    /// <param name="shippingAddress"></param>
    /// <param name="billingAddress"></param>
    /// <param name="createdAt"></param>
    public Address(Guid id, Guid userId, ShippingAddress shippingAddress, BillingAddress billingAddress, DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        ShippingAddress = shippingAddress;
        BillingAddress = billingAddress;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Id
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// Shipping Address
    /// </summary>
    public ShippingAddress ShippingAddress { get; set; } = null!;

    /// <summary>
    /// Billing Address
    /// </summary>
    public BillingAddress BillingAddress { get; set; } = null!;

    /// <summary>
    /// Created At
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}