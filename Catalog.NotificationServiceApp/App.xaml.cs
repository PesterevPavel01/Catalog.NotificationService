namespace Catalog.NotificationServiceApp;
#if ANDROID
using Catalog.NotificationServiceApp.Platforms.Android;
#endif

public partial class App : Microsoft.Maui.Controls.Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnStart()
    {
        base.OnStart();

        StartBackgroundSync();
    }

    private void StartBackgroundSync()
    {
#if ANDROID
        SyncScheduler.StartBackgroundSync();
#endif
    }
}