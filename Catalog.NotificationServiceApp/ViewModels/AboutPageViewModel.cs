using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Catalog.NotificationServiceApp.Models;
using Catalog.NotificationServiceApp.Application.Interfaces;

namespace Catalog.NotificationServiceApp.ViewModels;

public partial class AboutPageViewModel : ViewModelBase
{
    private readonly INotificationService _notificationService;

    public AboutPageViewModel(INotificationService questionService)
    {
        _notificationService = questionService;
        Title = "О программе";
    }

    [ObservableProperty]
    public partial string UiVersion { get; set; } = null!;

    [ObservableProperty]
    public partial AppVersion AppVersion { get; set; } = new();

    [RelayCommand]
    private async Task GetVersionAsync()
    {
        AppVersion = await _notificationService.GetVersionAsync();
        UiVersion = "1.0.0";
    }
}
