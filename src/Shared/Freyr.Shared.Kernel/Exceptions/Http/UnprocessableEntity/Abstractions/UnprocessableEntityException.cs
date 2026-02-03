using System.Net;
using Freyr.Shared.Kernel.Errors.Exceptions;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;

public abstract class UnprocessableEntityException(string message) : TreatableException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.UnprocessableEntity;
    
}
