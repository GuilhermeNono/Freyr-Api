using System.Net;
using Freyr.Shared.Kernel.Errors.Exceptions;

namespace Freyr.Shared.Kernel.Exceptions.Http.Unauthorized.Abstractions;

public abstract class UnauthorizedException(string message) : TreatableException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.Unauthorized;
}
