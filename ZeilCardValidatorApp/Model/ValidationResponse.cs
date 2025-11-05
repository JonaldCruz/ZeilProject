namespace ZeilCardValidatorApp.Model;
public class ValidationResponse
{
    public bool IsValid { get; set; }
    public string MaskedCardNumber { get; set; } = string.Empty;
    public string LastFourDigits { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}