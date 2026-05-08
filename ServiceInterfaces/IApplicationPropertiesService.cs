namespace ServiceInterfaces;

public interface IApplicationPropertiesService
{
    /// <summary>
    /// Gets the application version
    /// </summary>
    string Version { get; }
}
