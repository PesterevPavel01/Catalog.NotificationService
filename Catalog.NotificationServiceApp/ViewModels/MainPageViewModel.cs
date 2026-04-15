using Catalog.NotificationServiceApp.Application.Interfaces;
using Catalog.NotificationServiceApp.Application.Messages;
using Catalog.NotificationServiceApp.Models;
using Catalog.NotificationServiceApp.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;

namespace Catalog.NotificationServiceApp.ViewModels;

public partial class MainPageViewModel : ViewModelBase
{
    private readonly INotificationService _notificationService;

    public MainPageViewModel(INotificationService notificationService)
    { 
        _notificationService = notificationService;
        Title = "Каталог. Сервис уведомлений";
        RegisterMessages();
    }

    [ObservableProperty]
    private ObservableCollection<Message> _items;
   
    private void RegisterMessages()
    {
        WeakReferenceMessenger.Default.Register<MessageListUpdateCommand>(this, (r, message) =>
        {
            if (message.Value.Messages is null)
                return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                foreach (var item in message.Value.Messages.OrderByDescending(x => x.CreatedAt))
                    Items.Insert(0, item);
            });

            WeakReferenceMessenger.Default.Send(new ItemsContentChangedEvent());
        });
    }

    [RelayCommand]
    private void Reset()
    {
        Items = new ObservableCollection<Message>();
    }

    [RelayCommand]
    private async Task GotoAboutAsync()
        => await Shell.Current.GoToAsync(nameof(AboutPage));

    [RelayCommand]
    private async Task GetMessageHistoryAsync()
    { 
        var messageHistory = await _notificationService.InitialAsync();

        if (messageHistory is null || !messageHistory.Any())
        {
            Items = new ObservableCollection<Message>();
            return;
        }

        Items = new(messageHistory
            .OrderByDescending(x => x.CreatedAt));
    }

    [RelayCommand]
    private async Task GetLatestMessagesAsync()
    {
        var messageHistory = await _notificationService.GetLatestAsync();

        if (messageHistory is null || !messageHistory.Any())
        {
            Items = new ObservableCollection<Message>();
            return;
        }

        Items = new(messageHistory
            .OrderByDescending(x => x.CreatedAt));
    }
}