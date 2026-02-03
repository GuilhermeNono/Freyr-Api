using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Person;

public class PersonNotFoundException() : UnprocessableEntityException(ErrorMessage.Exception.PersonNotFound())
{
    
}