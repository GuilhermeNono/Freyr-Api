using System.Net;
using Freyr.Shared.Kernel.Errors.Exceptions;

namespace Freyr.Shared.Kernel.Exceptions.Http.Conflict.Abstractions;

public abstract class ConflictException(string message) : TreatableException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.Conflict;
}
