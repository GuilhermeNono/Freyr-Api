using Freyr.Shared.Kernel.Exceptions.Http.Internal.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class CheckpointsNotFoundFromThisBatchException : InternalException
{
    public CheckpointsNotFoundFromThisBatchException() : base(ErrorMessage.Exception.CheckpointsNotFoundFromThisBatch())
    {
    }
}