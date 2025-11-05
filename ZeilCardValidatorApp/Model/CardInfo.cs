namespace ZeilCardValidatorApp.Model;

public class CardInfo
{
    public bool IsValid { get; set; }
    public string LastFourDigits { get; set; } = string.Empty;
    public string MaskedNumber { get; set; } = string.Empty;
}