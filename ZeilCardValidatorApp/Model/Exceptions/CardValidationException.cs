namespace ZeilCardValidatorApp.Model.Exceptions;

public class CardValidationException : Exception
{
    public string ErrorCode { get; }
    
    public CardValidationException(string message) : base(message) { }
    
    public CardValidationException(string message, string errorCode = "CARD_VALIDATION_ERROR") 
        : base(message)
    {
        ErrorCode = errorCode;
    }
    
}