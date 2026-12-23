using System;

namespace HiSpeaker.ViewModels;

public partial class HostWindowViewModel:ViewModelBase
{
    
    private readonly IServiceProvider _serviceProvider;

    public HostWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
}