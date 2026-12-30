using EmployeeApi.Application;
using FluentValidation;

namespace EmployeeApi.Api.Middleware;

public sealed class ValidationExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DuplicateMobileException exception) when (!context.Response.HasStarted)
        {
            var errors = new Dictionary<string, string[]> { ["Mobile"] = [exception.Message] };
            await WriteErrors(context, StatusCodes.Status409Conflict, errors);
        }
        catch (ValidationException exception) when (!context.Response.HasStarted)
        {
            var errors = exception.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            await WriteErrors(context, StatusCodes.Status400BadRequest, errors);
        }
    }

    private static Task WriteErrors(HttpContext context, int status, Dictionary<string, string[]> errors)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(
            new HttpValidationProblemDetails(errors) { Status = status },
            options: (System.Text.Json.JsonSerializerOptions?)null, contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }
}
