using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using AndroidAppResource = Android.Resource;
using Message = Catalog.NotificationServiceApp.Models.Message;

namespace Catalog.NotificationServiceApp.Platforms.Android;

public static class NotificationHelper
{
    private const string ChannelId = "catalog_notifications";
    private const string ChannelName = "Каталог. Уведомления";

    public static void ShowNotification(Context context, Message message)
    {
        var notificationId = message.Id.ToString().GetHashCode();
        if (notificationId == 0) notificationId = new Random().Next();

        if (Build.VERSION.SdkInt >= (BuildVersionCodes)26)
        {
            var channel = new NotificationChannel(
                ChannelId,
                ChannelName,
                NotificationImportance.High)
            {
                Description = "Уведомления от сервера каталога"
            };

            channel.EnableVibration(true);
            channel.EnableLights(true);

            //не указываем channel.SetSound(null, null), чтобы было звуковое уведомление по умолчанию

            var manager = NotificationManagerCompat.From(context);
            manager.CreateNotificationChannel(channel);
        }

        // Intent для открытия приложения при нажатии
        var intent = new Intent(context, typeof(MainActivity));
        intent.SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop);
        intent.PutExtra("notification_id", message.Id.ToString());

        var pendingIntent = PendingIntent.GetActivity(
            context,
            notificationId,
            intent,
            PendingIntentFlags.Immutable);

        // Создаём уведомление
        var notification = new NotificationCompat.Builder(context, ChannelId)
            .SetContentTitle("Каталог")
            //.SetContentText(message.Title ?? "Новое уведомление")
            .SetContentText("Новое событие!")
            .SetSmallIcon(AndroidAppResource.Drawable.IcDialogInfo)
            .SetContentIntent(pendingIntent)
            .SetAutoCancel(true)
            .SetPriority(NotificationCompat.PriorityHigh)
            .SetDefaults(NotificationCompat.DefaultAll) // Звук + вибрация
            .Build();

        var notificationManager = NotificationManagerCompat.From(context);
        notificationManager.Notify(notificationId, notification);
    }
}