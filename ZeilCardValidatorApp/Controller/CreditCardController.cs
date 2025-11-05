using Microsoft.AspNetCore.Mvc;
using ZeilCardValidatorApp.Model;
using ZeilCardValidatorApp.Service.Interface;

namespace ZeilCardValidatorApp.Controller;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class CreditCardController : ControllerBase
{ 
    private readonly ICardValidationService _validationService; 
    private readonly ILogger<CreditCardController> _logger;
    
    public CreditCardController(ICardValidationService validationService, ILogger<CreditCardController> logger) 
    { 
        _validationService = validationService; 
        _logger = logger;
    } 
    
    [HttpPost("validateCardNumber")] 
    [ProducesResponseType(typeof(ValidationResponse), StatusCodes.Status200OK)] 
    [ProducesResponseType(StatusCodes.Status400BadRequest)] 
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ValidationResponse>> ValidateCardNumber([FromBody] ValidationRequest request) 
    { 
        if (!ModelState.IsValid) 
            return BadRequest(ModelState); 
        
        var result = await _validationService.ValidateCardNumberAsync(request.CardNumber); 
        
        var response = new ValidationResponse() 
        { 
            IsValid = result.IsValid, 
            MaskedCardNumber = result.MaskedNumber,
            LastFourDigits = result.LastFourDigits,
            Message = result.IsValid ? $"Credit Card Number ending with {result.LastFourDigits} is valid." : $"Credit Card Number ending with {result.LastFourDigits} is Invalid." 
        }; 
        
        return Ok(response);
   }
}

