using Freyr.Shared.Kernel.Exceptions.Http.Internal.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class ExternalOrderWithTreatablePagination : InternalException
{
    public ExternalOrderWithTreatablePagination() : base(ErrorMessage.Exception
        .ExternalOrderWithInternalPagination())
    {
    }
}
