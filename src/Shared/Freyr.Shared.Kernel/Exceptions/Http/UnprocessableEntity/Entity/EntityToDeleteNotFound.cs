using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Entity;

public class EntityToDeleteNotFound : UnprocessableEntityException
{
    public EntityToDeleteNotFound(string entity) : base(ErrorMessage.Exception.EntityDeleteNotFoundException(entity))
    {
    }
}
