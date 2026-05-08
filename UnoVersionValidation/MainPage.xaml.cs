namespace UnoVersionValidation;

using System.Net;
using Microsoft.UI.Xaml.Controls;
using PlatformProperties;
using ServiceInterfaces;
using ViewModels;
using Vssl.Samples.Services;
using Vssl.Samples.ViewModelInterfaces;

public sealed partial class MainPage : Page
{
    private IDispatchOnUIThread uiDispatcher;

    public MainPage()
    {
        this.InitializeComponent();

        this.uiDispatcher = new UIDispatcher();
        IApplicationPropertiesService applicationPropertiesService = new ApplicationPropertiesService();

        this.DataContext = new MainViewModel(this.uiDispatcher, applicationPropertiesService);
    }

    /// <summary>
    /// Gets the typed data context.
    /// </summary>
    public IMainViewModel VM => this.DataContext as IMainViewModel;
}
