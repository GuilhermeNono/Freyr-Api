using Freyr.Shared.Kernel.Exceptions.Http.NotFound.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Wallet;

public class WalletNotFoundException(Guid walletId) : NotFoundException(ErrorMessage.Exception.WalletNotFound(walletId))
{
    
}