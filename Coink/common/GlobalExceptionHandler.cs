using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Coink.Common;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = new ProblemDetails
        {
            Instance = httpContext.Request.Path
        };

        if (exception is PostgresException pg)
        {
            var (status, title) = pg.SqlState switch
            {
                "23505" => (StatusCodes.Status409Conflict, "Conflicto de datos (unique)"),
                "23503" => (StatusCodes.Status409Conflict, "Conflicto de datos (FK)"),
                _       => (StatusCodes.Status400BadRequest, "Error de validación en base de datos")
            };

            problem.Status = status;
            problem.Title = title;
            problem.Detail = pg.MessageText;

            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }

        problem.Status = StatusCodes.Status500InternalServerError;
        problem.Title = "Error inesperado";
        problem.Detail = "Ocurrió un error procesando la solicitud.";

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}