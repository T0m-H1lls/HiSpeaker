using System;
using CommunityToolkit.Mvvm.Input;

namespace HiSpeaker.ViewModels;

public partial class MainViewModel:ViewModelBase
{
    private MainWindowViewModel _mainVM;
    
    private readonly IServiceProvider _serviceProvider;
    
    public MainViewModel(MainWindowViewModel mainVM, IServiceProvider serviceProvider)
    {
        _mainVM = mainVM;
        _serviceProvider = serviceProvider;
    }

    [RelayCommand]
    void GoFriend()
    {
        _mainVM.GoToPageFriends();
    }
    
}