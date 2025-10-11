using System.Text.Json;
using Bank.Application.Attributes;
using Bank.Domain.Constants;
using Bank.Domain.Enums;
using Bank.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace Bank.Application.Middlewares;

public class PrettyMessageMiddleware
{
    private readonly RequestDelegate _next;

    public PrettyMessageMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var prettyMessageAttribute = endpoint?.Metadata.GetMetadata<PrettyMessageAttribute>();
        var originalBodyStream = context.Response.Body;
        using var memStream = new MemoryStream();
        context.Response.Body = memStream;

        try
        {
            await _next(context);

            memStream.Seek(0, SeekOrigin.Begin);
            var bodyText = await new StreamReader(memStream).ReadToEndAsync();
            memStream.Seek(0, SeekOrigin.Begin);

            object? data = null;
            if (!string.IsNullOrWhiteSpace(bodyText))
            {
                try
                {
                    data = JsonSerializer.Deserialize<object>(bodyText,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch
                {
                    data = bodyText;
                }
            }

            int statusCode = context.Response.StatusCode;

            string message = statusCode switch
            {
                200 => ApiStatusMessages.Ok,
                201 => ApiStatusMessages.Created,
                400 => ApiStatusMessages.BadRequest,
                401 => ApiStatusMessages.Unauthorized,
                404 => ApiStatusMessages.NotFound,
                500 => ApiStatusMessages.InternalServerError,
                _ => ApiStatusMessages.Unknown
            };

            var errors = new List<string>();
            string stack = "";

            if (statusCode == 200 && prettyMessageAttribute != null)
            {
                message = prettyMessageAttribute.SuccessMessage;
            }
            else if (prettyMessageAttribute != null) 
            {
                message = prettyMessageAttribute.ErrorMessage;
            }

            if (statusCode >= (int)ApiStatus.BadRequest && data != null)
                errors.Add(data.ToString()!);

            if (statusCode >= (int)ApiStatus.InternalServerError && data != null)
                stack = data.ToString()!;

            bool success = statusCode >= (int)ApiStatus.Success && statusCode < 300;
            
            var apiResponse = new
            {
                errors,
                stack,
                message,
                success,
                status = statusCode,
                data = success ? data : null
            };

            context.Response.Body = originalBodyStream;
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(apiResponse,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
        }
        catch (Exception ex)
        {
            context.Response.Body = originalBodyStream;

            int statusCode;
            string message = ex.Message;
            object errors;
            string stack = ex.StackTrace ?? "";

            if (ex is FluentValidation.ValidationException validationEx)
            {
                statusCode = 400;
                errors = validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );
            }
            else
            {
                if (ex is ValidationException || ex is BusinessException)
                    statusCode = 400;
                else if (ex is NotFoundException)
                    statusCode = 404;
                else if (ex is UnauthorizedException)
                    statusCode = 401;
                else if (ex is UnexpectedException)
                    statusCode = 500;
                else
                    statusCode = 500;
                errors = new List<string> { ex.Message };
            }

            bool success = statusCode >= (int)ApiStatus.Success && statusCode < 300;

            var apiResponse = new
            {
                errors,
                stack,
                message,
                success,
                status = statusCode,
                data = (object?)null
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(apiResponse,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
        }
    }
}