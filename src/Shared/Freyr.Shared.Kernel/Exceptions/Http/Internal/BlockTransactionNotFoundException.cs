using Freyr.Shared.Kernel.Exceptions.Http.Internal.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class BlockTransactionNotFoundException(Guid blockId) : InternalException(ErrorMessage.Exception.BlockTransactionNotFound(blockId))
{
    
}