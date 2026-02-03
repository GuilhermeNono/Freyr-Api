using Freyr.Shared.Kernel.Exceptions.Http.NotFound.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Wallet;

public class WalletUserNotFoundException(Guid userId) : NotFoundException(ErrorMessage.Exception.WalletUserNotFound(userId))
{
    
}