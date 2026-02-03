using Freyr.Shared.Kernel.Enums.Smart.Base;

namespace Freyr.Shared.Kernel.Enums.Smart;

public sealed class ContentType(string value, int index) : SmartEnum<ContentType>(value, index)
{
    public static readonly ContentType Json = new ("application/json", 1);
    public static readonly ContentType Xml = new ("application/xml", 2);
    public static readonly ContentType FormUrlEncoded = new ("application/x-www-form-urlencoded", 2);
}