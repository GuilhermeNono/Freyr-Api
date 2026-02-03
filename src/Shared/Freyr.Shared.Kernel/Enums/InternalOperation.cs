using System.ComponentModel;

namespace Freyr.Shared.Kernel.Enums;

public enum InternalOperation
{
    [Description("Create")]
    C,
    [Description("Update")]
    U,
    [Description("Delete")]
    D
}
