using System.Net;
using Freyr.Shared.Kernel.Errors.Exceptions;

namespace Freyr.Shared.Kernel.Exceptions.Http.BadRequest.Abstractions;

public abstract class BadRequestException(string message) : TreatableException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.BadRequest;
}
