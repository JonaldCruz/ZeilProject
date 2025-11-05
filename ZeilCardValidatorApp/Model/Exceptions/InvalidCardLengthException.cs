namespace ZeilCardValidatorApp.Model.Exceptions;

public class InvalidCardLengthException : CardValidationException
{
    public InvalidCardLengthException(string message) 
        : base(message, "INVALID_CARD_LENGTH")
    {
    }
}