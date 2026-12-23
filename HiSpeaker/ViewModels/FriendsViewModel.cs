using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HiSpeaker.Models;

namespace HiSpeaker.ViewModels;

public partial class FriendsViewModel:ViewModelBase
{
    private readonly IServiceProvider _serviceProvider;
     private MainWindowViewModel _mainVM;

    [ObservableProperty] private ObservableCollection<User> _usersList = new ObservableCollection<User>
    {
        new User { Id = 1, Username = "Woods" },
        new User { Id = 2, Username = "RickSanches"}
    };

    public FriendsViewModel(IServiceProvider serviceProvider, MainWindowViewModel mainVm)
    {
        _serviceProvider = serviceProvider;
        _mainVM = mainVm;
        UsersList = new ObservableCollection<User>(_usersList);
    }

    [RelayCommand]
    void GoBack()
    {
        _mainVM.GoBack();
    }
    
}