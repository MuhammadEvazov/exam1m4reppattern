using System;
using System.Diagnostics;

namespace WebApi.MddleWares;

public class ExceptionMiddleWare
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleWare> _logger;

    public ExceptionMiddleWare(RequestDelegate next, ILogger<ExceptionMiddleWare> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew(); // запускаем таймер

        try
        {
            await _next(context); // вызываем следующий middleware / контроллер
        }
        catch (Exception ex)
        {
            stopwatch.Stop(); // останавливаем таймер
            await HandleExceptionAsync(context, ex, stopwatch.ElapsedMilliseconds);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex, long elapsedMilliseconds)
    {
        _logger.LogError(ex, "Ошибка после {ElapsedMilliseconds} ms", elapsedMilliseconds);

        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var result = new
        {
            Message = "Internal server error",
            Error = ex.Message,
            DurationMs = elapsedMilliseconds
        };

        await context.Response.WriteAsJsonAsync(result);
    }
}
