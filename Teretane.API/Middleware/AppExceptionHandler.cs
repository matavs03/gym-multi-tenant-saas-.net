using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Teretane.Application.Common.Exceptions;

namespace Teretane.API.Middleware
{
    public class AppExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Resurs nije pronađen"),
                ValidationException => (StatusCodes.Status400BadRequest, "Neispravan zahtev"),
                DbUpdateException => (StatusCodes.Status409Conflict, "Operacija nije moguća zbog povezanih podataka"),
                _ => (StatusCodes.Status500InternalServerError, "Došlo je do neočekivane greške"),
            };

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(
                new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Detail = exception.Message,
                },
                cancellationToken);

            return true;
        }
    }
}
