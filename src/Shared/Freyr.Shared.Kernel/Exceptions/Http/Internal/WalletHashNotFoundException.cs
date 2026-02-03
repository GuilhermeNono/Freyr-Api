using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class WalletHashNotFoundException(string hash) : UnprocessableEntityException(ErrorMessage.Exception.WalletHashNotFound(hash))
{
    
}