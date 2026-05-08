namespace ViewModels;

using System.ComponentModel;
using Vssl.Samples.ViewModelInterfaces;

public interface IMainViewModel : IBaseViewModel
{
    /// <summary>
    /// Gets the App version number
    /// </summary>
    string AppVersion { get; }
}
