namespace ViewModels;

using System;
using System.Collections.Generic;
using System.Text;
using ServiceInterfaces;
using Vssl.Samples.ViewModelInterfaces;
using Vssl.Samples.ViewModels;

public class MainViewModel : BaseViewModel, IMainViewModel
{
    private IApplicationPropertiesService propertyService;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel" /> class.
    /// </summary>
    /// <param name="dispatcher">The dispatcher used to marshal onto the UI thread</param>
    public MainViewModel(IDispatchOnUIThread dispatcher, IApplicationPropertiesService propertyService)
        : base(dispatcher)
    {
        this.propertyService = propertyService;
        this.AppVersion = propertyService.Version;
    }

    /// <summary>
    /// Gets the App version number
    /// </summary>
    public string AppVersion { get; private set; }
}
