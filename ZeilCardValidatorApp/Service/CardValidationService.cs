using ZeilCardValidatorApp.Helpers;
using ZeilCardValidatorApp.Model;
using ZeilCardValidatorApp.Model.Exceptions;
using ZeilCardValidatorApp.Service.Interface;

namespace ZeilCardValidatorApp.Service;

public class CardValidationService : ICardValidationService
{
    private readonly ILogger<CardValidationService> _logger;
    
    public CardValidationService(ILogger<CardValidationService> logger)
    {
        _logger = logger;
    }

    public async Task<CardInfo> ValidateCardNumberAsync(string cardNumber)
    {
        try
        {
            //  error handling and luhn val logic is handled here
            var isValid = LuhnValidator.IsValidCardNumber(cardNumber);

            var cardInfo = new CardInfo
            {
                IsValid = isValid,
                MaskedNumber = GetMaskedCardNumber(cardNumber),
                LastFourDigits = GetLastFourDigits(cardNumber)
            };
            
            _logger.LogInformation("Card validated successfully - Masked Card Number: {MaskedCardNumber}, Valid: {IsValid}", 
                cardInfo.MaskedNumber, isValid);
            
            return cardInfo;
        }
        catch (CardValidationException cve)
        {
            // re throw and let middleware handle card validation exception
            throw cve;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during card validation");
            throw new CardProcessingException("An error occurred while validating the card");
        }
    }
    
    private string GetLastFourDigits(string cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
            return string.Empty;

        return cardNumber.Substring(cardNumber.Length - 4);
    }
    
    private string GetMaskedCardNumber(string cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
            return string.Empty;
        
        var lastFourNumbers = cardNumber.Substring(cardNumber.Length - 4);;
        var maskedCardNumber = new String('*', cardNumber.Length - 4);
        return maskedCardNumber + lastFourNumbers;
    }
}