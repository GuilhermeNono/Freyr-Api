using Freyr.Shared.Kernel.Exceptions.Http.BadRequest.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.BadRequest;

public class DocumentNumberHasToBeFormatedException(string documentNumber) : BadRequestException(ErrorMessage.Exception.DocumentNumberHasToBeFormated(documentNumber))
{
    
}
