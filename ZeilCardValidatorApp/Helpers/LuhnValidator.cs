using ZeilCardValidatorApp.Model.Exceptions;

namespace ZeilCardValidatorApp.Helpers;

public static class LuhnValidator
{
    public static bool IsValidCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
        {
            throw new InvalidCardFormatException("Card number cannot be null or empty");
        }

        // normalise data
        var digits = cardNumber.Replace(" ", "").Replace("-", "");
    
        if (!digits.All(char.IsDigit))
        {
            throw new InvalidCardFormatException("Card number can only contain digits.");
        }

        if (digits.Length < 12 || digits.Length > 19)
        {
            throw new InvalidCardLengthException("Card number length is invalid.");
        }

        int sum = 0;
        bool alternate = false;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int digit = digits[i] - '0'; // converts a char into int faster and cleaner
            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                    digit -= 9;
            }
            
            sum += digit;
            alternate = !alternate;
        }
        
        return sum % 10 == 0;
    }
}