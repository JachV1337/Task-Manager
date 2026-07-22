using System.Net;
using System.Text.Json;

namespace Task_Manager.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new
            {
                status = 500,
                message = "Wystąpił nieoczekiwany błąd."
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}