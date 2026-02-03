namespace Freyr.Shared.Kernel.Configuration;

public interface ICryptographyConfiguration
{
    public string Key { get; set; }
    public string Iv { get; set; }
}