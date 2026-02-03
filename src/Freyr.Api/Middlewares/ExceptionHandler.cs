using Freyr.Shared.Kernel.Errors.Catcher.Interfaces;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Freyr.Api.Middlewares;

public sealed class ExceptionHandler : IExceptionHandler
{

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var errorCatcher = httpContext.RequestServices.GetService<IErrorCatcher>();
        var response = httpContext.Response;

        var error = errorCatcher?.Catch(exception);

        response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(new JsonResult(error) { StatusCode = error?.First().StatusCode }, cancellationToken: cancellationToken);

        return true;
    }
}