using Android.Content;
using AndroidApp = Android.App.Application;

namespace Catalog.NotificationServiceApp.Platforms.Android;

public static class SyncScheduler
{
    public static void StartBackgroundSync()
    {
        var intent = new Intent(AndroidApp.Context, typeof(ForegroundSyncService));
        AndroidApp.Context.StartForegroundService(intent);
    }
}