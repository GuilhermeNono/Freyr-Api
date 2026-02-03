using Freyr.Shared.Kernel.Exceptions.Http.BadRequest.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.BadRequest;

public class DocumentIsAlreadyInUseException(string document) : BadRequestException(ErrorMessage.Exception.DocumentIsAlreadyInUseException(document))
{
    
}
