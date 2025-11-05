namespace ZeilCardValidatorApp.Model.Exceptions;

public class CardProcessingException : Exception
{
    public CardProcessingException(string message) : base(message) { }
}