using System;

namespace HiSpeaker.ViewModels;

public partial class ClientWindowViewModel:ViewModelBase
{

    private readonly IServiceProvider _serviceProvider;
    public ClientWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
}