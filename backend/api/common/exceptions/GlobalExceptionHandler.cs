using System;
using Microsoft.AspNetCore.Diagnostics;

namespace api.common.exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if(exception is not null)
        {
            Log.Error(exception, "An unhandled exception occurred while processing the request.");

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";

            var errorResponse = new
            {
                Message = "An unexpected error occurred. Please try again later."
            };

            return new ValueTask<bool>(httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken)
                .ContinueWith(_ => true, cancellationToken));
        }
        return new ValueTask<bool>(false);
    }
}
