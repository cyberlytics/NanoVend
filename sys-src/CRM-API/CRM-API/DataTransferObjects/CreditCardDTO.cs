using System.ComponentModel.DataAnnotations;

namespace CRM_API.DataTransferObjects;

/// <summary>
/// Create Credit Card Data Transfer Object
/// </summary>
public class CreateCreditCardDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="cardType"></param>
    /// <param name="cardNumber"></param>
    /// <param name="cardHolder"></param>
    /// <param name="expiryMonth"></param>
    /// <param name="expiryYear"></param>
    /// <param name="cvc"></param>
    public CreateCreditCardDto(string cardType, string cardNumber, string cardHolder, int expiryMonth, int expiryYear, string cvc)
    {
        CardType = cardType;
        CardNumber = cardNumber;
        CardHolder = cardHolder;
        ExpiryMonth = expiryMonth;
        ExpiryYear = expiryYear;
        Cvc = cvc;
    }

    /// <summary>
    /// Card Type
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string CardType { get; set; }
    
    /// <summary>
    /// Card Number
    /// </summary>
    [Required(AllowEmptyStrings = false)] 
    [RegularExpression("[0-9]{13,19}")]
    public string CardNumber { get; set; }
    
    /// <summary>
    /// Card Holder
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string CardHolder { get; set; }
    
    /// <summary>
    /// Expiry Month
    /// </summary>
    [Required]
    public int ExpiryMonth { get; set; }
    
    /// <summary>
    /// Expiry Year
    /// </summary>
    [Required]
    public int ExpiryYear { get; set; }
    
    /// <summary>
    /// Cvc
    /// </summary>
    [Required]
    public string Cvc { get; set; }
}