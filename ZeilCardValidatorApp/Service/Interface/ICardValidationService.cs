using ZeilCardValidatorApp.Model;

namespace ZeilCardValidatorApp.Service.Interface;

public interface ICardValidationService
{
    Task<CardInfo>  ValidateCardNumberAsync(string cardNumber);
}