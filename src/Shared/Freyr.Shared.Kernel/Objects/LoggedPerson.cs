using Freyr.Shared.Kernel.Enums.Smart;
using Freyr.Shared.Kernel.Helpers;

namespace Freyr.Shared.Kernel.Objects;

public class LoggedPerson
{
    public Guid? Id { get; init; }
    public string Name { get; init; } = DefaultUserOperation.Anonymous;
    public IEnumerable<string> Roles { get; init; } = [];
    public bool IsAuthenticated => Id is not null; 
    public bool IsAdministrator => Roles.Contains(RoleHelper.Administrator);
    public static LoggedPerson Anonymous() => new ();
    public static LoggedPerson System() => new (){Name = DefaultUserOperation.System};

    public LoggedPerson()
    {
    }
}
