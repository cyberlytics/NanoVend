using System.ComponentModel.DataAnnotations;

namespace NV_CRM_Service.DataTransferObjects;

public class CreditCardDto
{
    
}

public class CreateCreditCardDto
{
    [Required(AllowEmptyStrings = false)]
    public string CardType { get; set; }
    
    [Required(AllowEmptyStrings = false)] 
    [RegularExpression("[0-9]{13,19}")]
    public string CardNumber { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    public string CardHolder { get; set; }
    
    [Required]
    public int ExpiryMonth { get; set; }
    
    [Required]
    public int ExpiryYear { get; set; }
    
    [Required]
    public string Cvc { get; set; }
}