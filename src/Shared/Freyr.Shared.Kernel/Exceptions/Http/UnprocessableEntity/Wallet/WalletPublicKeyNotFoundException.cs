using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Wallet;

public class WalletPublicKeyNotFoundException(string publicKey) : UnprocessableEntityException(ErrorMessage.Exception.WalletPublicKeyNotFound(publicKey))
{
    
}