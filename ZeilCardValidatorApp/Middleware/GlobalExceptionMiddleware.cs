using System.Net;
using System.Runtime.InteropServices;
using System.Text.Json;
using ZeilCardValidatorApp.Model;
using ZeilCardValidatorApp.Model.Exceptions;

namespace ZeilCardValidatorApp.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        HttpStatusCode statusCode;
        string errorCode = "CARD_VALIDATION_ERROR";
        string message = "An unexpected error occurred.";
        
        switch (ex)
        {
            case InvalidCardLengthException icve:
                statusCode = HttpStatusCode.BadRequest;
                errorCode = icve.ErrorCode;
                message = icve.Message;
                break;
            case InvalidCardFormatException icfe:
                statusCode = HttpStatusCode.BadRequest;
                errorCode = icfe.ErrorCode;
                message = icfe.Message;
                break;
            case CardValidationException cve:
                statusCode = HttpStatusCode.BadRequest;
                errorCode = cve.ErrorCode;
                message = cve.Message;
                break;
            default:
                statusCode = HttpStatusCode.InternalServerError;
                break;
        }
        
        var errorResponse = new ErrorResponse
        {
            Status = (int)statusCode,
            ErrorCode = errorCode,
            Message = message,
            Timestamp = DateTime.UtcNow
        };
        
        var payload = JsonSerializer.Serialize(errorResponse);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int) statusCode;
        return context.Response.WriteAsync(payload);
    }
}