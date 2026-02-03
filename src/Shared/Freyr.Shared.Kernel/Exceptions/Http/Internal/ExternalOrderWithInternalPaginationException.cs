using Freyr.Shared.Kernel.Exceptions.Http.Internal.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class ExternalOrderWithInternalPaginationException : InternalException
{
    public ExternalOrderWithInternalPaginationException() : base(ErrorMessage.Exception.ExternalOrderWithInternalPagination())
    {
    }
}