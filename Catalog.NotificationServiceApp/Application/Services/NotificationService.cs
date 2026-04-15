using Catalog.NotificationServiceApp.Application.Interfaces;
using Catalog.NotificationServiceApp.Models;
using System.Net.Http.Json;

namespace Catalog.NotificationServiceApp.Application.Services;

public class NotificationService : INotificationService
{
    private readonly HttpClient _httpClient;

    private DateTime _lastSyncDateUtc = default;

    private readonly object _lock = new();

    public NotificationService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(AppData.WebApiUrl)
        };

        var baseAdress = _httpClient.BaseAddress;
    }

    public Task<string> Authenticate()
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Message>?> InitialAsync()
    {
        var syncDate = DateTime.UtcNow.AddMonths(-1);
        
        try
        {            
            var response = await _httpClient.GetAsync($"latest?lastSyncDateUtc={syncDate:yyyy-MM-ddTHH:mm:ss}");

            if (!response.IsSuccessStatusCode)
                return [];

            var result = await response.Content.ReadFromJsonAsync<LatestChangesOrderDto>();

            if (result is null || result.Messages is null)
                return [];

            lock (_lock)
            {
                _lastSyncDateUtc = result.SyncDateTimeUtc;
            }

            return result.Messages;
        }
        catch (Exception ex)
        {
            var message = ex.Message;
            return [];
        }
    }

    public async Task<IEnumerable<Message>?> GetLatestAsync()
    {
        DateTime syncDate;

        lock (_lock)
        {
            if (_lastSyncDateUtc == default)
                return [];

            syncDate = _lastSyncDateUtc;
        }

        try
        {
            var response = await _httpClient.GetAsync($"latest?lastSyncDateUtc={syncDate:yyyy-MM-ddTHH:mm:ss}");

             if (!response.IsSuccessStatusCode)
                return [];

            var result = await response.Content.ReadFromJsonAsync<LatestChangesOrderDto>();

            if (result is null || result.Messages is null)
                return [];

            lock (_lock)
            {
                _lastSyncDateUtc = result.SyncDateTimeUtc;
            }

            return result.Messages;
        }
        catch (Exception ex)
        {
            var message = ex.Message;
            return [];
        }
    }

    public Task<AppVersion> GetVersionAsync()
    {
        return Task.FromResult(new AppVersion() {Branch = "master", Commit = "Initialize", Version = "1.0"});
    }
}
