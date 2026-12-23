using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using HiSpeaker.ViewModels;
using HiSpeaker.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HiSpeaker;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    
    public App( )
    {
        
    }
    public App(IServiceProvider provider)
    {
        _serviceProvider = provider;
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();
            var win = _serviceProvider.GetRequiredService<MainWindow>();
            var vm = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            win.DataContext = vm;
            desktop.MainWindow = win;
        }

        base.OnFrameworkInitializationCompleted();
    }
    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}