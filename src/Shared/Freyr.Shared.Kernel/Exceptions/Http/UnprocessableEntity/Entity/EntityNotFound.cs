using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Entity;

public class EntityNotFound : UnprocessableEntityException
{
    protected EntityNotFound(long id, string entityName) : base(ErrorMessage.Exception.EntityNotFound(id, entityName))
    {
    }  
    protected EntityNotFound(Guid id, string entityName) : base(ErrorMessage.Exception.EntityNotFound(id, entityName))
    {
    }

    public EntityNotFound(string message) : base(message)
    {
    }
}
