using Freyr.Shared.Kernel.Exceptions.Http.Internal.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class ProhibitedBalanceAmountException(decimal points) : InternalException(ErrorMessage.Exception.ProhibitedBalanceAmount(points))
{
    
}