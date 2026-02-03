using Freyr.Shared.Kernel.Exceptions.Http.Internal.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Internal;

public class MigrationConnectionException : InternalException
{
    public MigrationConnectionException(string? connectionString) : base(ErrorMessage.Exception.MigrationConnection(connectionString))
    {
    }
}