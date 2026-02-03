using System.Net;
using Freyr.Shared.Kernel.Errors.Exceptions;

namespace Freyr.Shared.Kernel.Exceptions.Http.NotFound.Abstractions;

public abstract class NotFoundException(string message) : TreatableException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.NotFound;
}
