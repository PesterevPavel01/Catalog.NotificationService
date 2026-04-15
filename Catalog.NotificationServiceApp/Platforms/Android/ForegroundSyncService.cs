using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using Catalog.NotificationServiceApp.Application.Interfaces;
using Catalog.NotificationServiceApp.Application.Messages;
using CommunityToolkit.Mvvm.Messaging;
using AndroidApp = Android;

namespace Catalog.NotificationServiceApp.Platforms.Android;

[Service(ForegroundServiceType = ForegroundService.TypeDataSync)]
public class ForegroundSyncService : Service
{
    private const int NotificationId = 1001;
    private const string SyncChannelId = "catalog_sync";
    private const string SyncChannelName = "Синхронизация каталога";

    private System.Timers.Timer? _timer;
    private INotificationService? _notificationService;

    public override IBinder? OnBind(Intent? intent) => null;

    public override void OnCreate()
    {
        base.OnCreate();

        var serviceProvider = IPlatformApplication.Current?.Services;

        if (serviceProvider != null)
        {
            _notificationService = serviceProvider.GetService<INotificationService>();
        }
    }

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        StartForegroundService();
        StartSyncTimer();
        return StartCommandResult.Sticky; // Перезапустить, если система убьёт
    }

    private void StartForegroundService()
    {
        // Создаём канал для сервиса
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(
                SyncChannelId,
                "Синхронизация каталога",
                NotificationImportance.Low);

            var manager = GetSystemService(NotificationService) as NotificationManager;
            manager?.CreateNotificationChannel(channel);
        }

        var notification = new NotificationCompat.Builder(this, SyncChannelId)
            .SetContentTitle("Каталог")
            .SetContentText("Синхронизация данных активна...")
            .SetSmallIcon(AndroidApp.Resource.Drawable.IcDialogInfo)
            .SetOngoing(true)
            .Build();


        if (Build.VERSION.SdkInt >= BuildVersionCodes.UpsideDownCake)
        {
            StartForeground(NotificationId, notification, ForegroundService.TypeDataSync);
        }
        else
        {
            StartForeground(NotificationId, notification);
        }
    }

    private void StartSyncTimer()
    {
        _timer = new System.Timers.Timer(60 * 1000); // 60 секунд
        _timer.Elapsed += async (sender, e) => await PerformSync();
        _timer.Start();
    }

    private async Task PerformSync()
    {
        try
        {
            if (_notificationService == null) return;

            var newMessages = await _notificationService.GetLatestAsync();

            if (newMessages != null && newMessages.Any())
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    WeakReferenceMessenger.Default.Send(
                    new MessageListUpdateCommand(
                        new NewMessageRecivedCommandArgs(newMessages)));

                });

                foreach (var message in newMessages)
                {
                    NotificationHelper.ShowNotification(this, message);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Sync error: {ex.Message}");
        }
    }

    public override void OnDestroy()
    {
        _timer?.Stop();
        _timer?.Dispose();
        base.OnDestroy();
    }
}