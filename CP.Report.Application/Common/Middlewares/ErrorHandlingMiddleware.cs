using CP.Report.Domain.Shared;
using CP.Report.Domain.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace CP.Report.Application.Common.Middlewares;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            await HandleException(context, e);
        }
    }

    private Task HandleException(HttpContext context, Exception exception)
    {
        var code = (int)HttpStatusCode.InternalServerError;
        var message = "Đã xảy ra lỗi trong quá trình xử lý";
        string errorCode = null;
        object redirectResponse = null;
        var details = string.Empty;
        var validationErrors = new List<ValidationResult>();
        switch (exception)
        {
            case HttpStatusException ex:
                code = (int)ex.StatusCode;
                message = ex.Message;
                errorCode = ex.ErrorCode;
                break;
            case FluentValidation.ValidationException ex:
                code = (int)HttpStatusCode.BadRequest;
                message = ex.Message;
                errorCode = ((int)HttpStatusCode.BadRequest).ToString();
                break;
            //case ApplicationException ex:
            //    code = (int)HttpStatusCode.BadRequest;
            //    message = ex.Message;
            //    errorCode = ((int)HttpStatusCode.BadRequest).ToString();
            //    break;
            case UnauthorizedAccessException ex:
                code = (int)HttpStatusCode.Unauthorized;
                message = ex.Message;
                errorCode = ((int)HttpStatusCode.Unauthorized).ToString();
                break;
            case MovedPermanentlyException ex:
                code = ex.StatusCode;
                message = ex.Message;
                errorCode = ex.ErrorCode;
                redirectResponse = ex.RedirectResponse;
                break;
            case UserFriendlyException ex:
                code = ex.StatusCode;
                message = ex.Message;
                errorCode = ex.ErrorCode;
                 details = ex.Details;
                validationErrors= ex.ValidationErrors;
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = code;
               
                break;
        }
        _logger.LogError(exception, message);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = code;
        return context.Response.WriteAsync(JsonConvert.SerializeObject(new BaseResponse<object>()
        {
            Result = null,
            TargetUrl = null,
            Success = false,
            UnAuthorizedRequest = code == 401,
            Error = new Error()
            {
                Code = errorCode,
                Message = message,
                Details = details,
                ValidationErrors = validationErrors
            }
        }));
        //var excContent = new ExceptionContent()
        //{
        //    Message = message,
        //    ErrorCode = errorCode,
        //    RedirectResponse = redirectResponse, // Chỉ trả về RedirectResponse nếu là lỗi 301
        //    Error = new ErrorContent
        //    {
        //        Code = errorCode,
        //        Message = message
        //    }
        //};
        //return context.Response.WriteAsync(JsonConvert.SerializeObject(excContent));
    }
}
