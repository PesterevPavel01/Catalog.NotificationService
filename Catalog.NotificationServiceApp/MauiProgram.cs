using Catalog.NotificationServiceApp.ViewModels;
using Catalog.NotificationServiceApp.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Catalog.NotificationServiceApp.Application.Services;
using Catalog.NotificationServiceApp.Application.Interfaces;

namespace Catalog.NotificationServiceApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<AboutPage>();
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<AboutPageViewModel>();
            builder.Services.AddSingleton<INotificationService, NotificationService>();

            return builder.Build();

        }
    }
}
