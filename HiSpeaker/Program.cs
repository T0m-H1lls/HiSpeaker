using Avalonia;
using System;
using HiSpeaker.Services;
using HiSpeaker.ViewModels;
using HiSpeaker.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HiSpeaker;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder().ConfigureServices(s =>
        {
            s.AddTransient<AudioService>();
            s.AddTransient<MainView>();
            s.AddTransient<MainViewModel>();
            s.AddTransient<FriendsViewModel>();
            s.AddTransient<FriendsView>();
            s.AddTransient<MainWindowViewModel>();
            s.AddTransient<MainWindow>();

        }).Build(); 
        BuildAvaloniaApp(host.Services)
            .StartWithClassicDesktopLifetime(args);
    }
    

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure(()=> new App())
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

        
    public static AppBuilder BuildAvaloniaApp(IServiceProvider serviceProvider)
        => AppBuilder.Configure(()=> new App(serviceProvider))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}