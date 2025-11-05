namespace ZeilCardValidatorApp.Model.Exceptions;

public class InvalidCardFormatException : CardValidationException
{
    public InvalidCardFormatException(string message) 
        : base(message, "INVALID_CARD_FORMAT")
    {
    }
}