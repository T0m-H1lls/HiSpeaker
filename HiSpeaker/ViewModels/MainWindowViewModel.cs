using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HiSpeaker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{

    [ObservableProperty] private ViewModelBase _currentPage;
    private readonly IServiceProvider _serviceProvider;

    public MainWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        CurrentPage = new MainViewModel(this,serviceProvider);
    }
    
    [RelayCommand]
    public void GoToPageFriends()
    {
        CurrentPage = new FriendsViewModel(_serviceProvider,this);
    }

    public void GoBack()
    {
        CurrentPage = new MainViewModel(this,_serviceProvider);
    }

}