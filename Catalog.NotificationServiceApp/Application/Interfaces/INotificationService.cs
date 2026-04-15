using Catalog.NotificationServiceApp.Models;

namespace Catalog.NotificationServiceApp.Application.Interfaces;

public interface INotificationService
{
    Task<AppVersion> GetVersionAsync();

    Task<String> Authenticate();

    Task<IEnumerable<Message>?> GetLatestAsync();

    Task<IEnumerable<Message>?> InitialAsync();
    
}
