using System.Text.Json;
using UserService.Core.Exceptions;
using UserService.Core.Repositories;
using UserService.Domain;

namespace UserService.Web.Configuration.Middlewares;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IServiceScopeFactory scopeFactory)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var eventId = Guid.NewGuid();
        var parameters = await CollectParametersAsync(context);

        try
        {
            using var scope = scopeFactory.CreateScope();
            var journalRepository = scope.ServiceProvider.GetRequiredService<IJournalRepository>();
            var journal = Journal.Create(eventId, parameters, exception.ToString());
            await journalRepository.AddAsync(journal);
        }
        catch (Exception journalEx)
        {
            logger.LogError(journalEx, "Failed to save exception to journal. Event ID: {EventId}", eventId);
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        object response;

        if (exception is SecureException)
        {
            var typeName = exception.GetType().Name.Replace("Exception", string.Empty);
            response = new
            {
                type = typeName,
                id = eventId.ToString(),
                data = new { message = exception.Message }
            };
        }
        else
        {
            logger.LogError(exception, "Unhandled exception. Event ID: {EventId}", eventId);
            response = new
            {
                type = "Exception",
                id = eventId.ToString(),
                data = new { message = $"Internal server error ID = {eventId}" }
            };
        }

        await context.Response.WriteAsJsonAsync(response);
    }

    private static async Task<string> CollectParametersAsync(HttpContext context)
    {
        var parameters = new Dictionary<string, object?>();

        foreach (var (key, value) in context.Request.Query)
            parameters[$"query.{key}"] = value.ToString();

        if (context.Request.ContentLength > 0)
        {
            context.Request.EnableBuffering();
            context.Request.Body.Position = 0;
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
            parameters["body"] = body;
        }

        return JsonSerializer.Serialize(parameters);
    }
}

public static class ExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionMiddleware>();
    }
}