namespace PlatformProperties;

using ServiceInterfaces;
using Windows.ApplicationModel;

public class ApplicationPropertiesService : IApplicationPropertiesService
{
    private PackageId packageId;

    /// Initializes a new instance of the <see cref="ApplicationPropertiesService"/> class.
    /// </summary>
    public ApplicationPropertiesService()
    {
        this.packageId = Windows.ApplicationModel.Package.Current.Id;
    }

    /// <summary>
    /// Gets the application version.
    /// </summary>
    public string Version
    {
        get
        {
            var v = this.packageId.Version;
            return $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
        }
    }
}

