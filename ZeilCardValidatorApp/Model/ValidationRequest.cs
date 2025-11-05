using System.ComponentModel.DataAnnotations;

namespace ZeilCardValidatorApp.Model;
public class ValidationRequest
{
    [Required(ErrorMessage = "Card number is required")]
    [RegularExpression(@"^[\d\s\-]+$", ErrorMessage = "Card number can only contain digits, spaces, and dashes")]
    public string CardNumber { get; set; } = string.Empty;
}