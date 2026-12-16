using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace MeltPizza.API;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (KeyNotFoundException ex)
        {
            await WriteErrorAsync(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Conflicto de concurrencia en base de datos.");
            await WriteErrorAsync(
                context,
                HttpStatusCode.Conflict,
                "El registro fue modificado por otra operación. Recargá los datos e intentá nuevamente.");
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al actualizar la base de datos.");
            await WriteErrorAsync(
                context,
                HttpStatusCode.BadRequest,
                "No se pudo completar la operación por una restricción de datos o clave inexistente.");
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado no controlado.");
            await WriteErrorAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Ocurrió un error interno en el servidor.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string mensaje)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var payload = JsonSerializer.Serialize(new { mensaje });
        await context.Response.WriteAsync(payload);
    }
}