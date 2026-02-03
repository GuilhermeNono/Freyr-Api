using Freyr.Shared.Kernel.Errors.Abstractions;
using Freyr.Shared.Kernel.Errors.Exceptions.Http;

namespace Freyr.Shared.Kernel.Errors.Exceptions;

public interface ITreatableException : IHttpException
{
    IEnumerable<Error> ThrowHandledException();
}
