namespace Catalog.NotificationServiceApp.Models;

public sealed record LatestChangesOrderDto
{
    public DateTime SyncDateTimeUtc { get; set; }

    public IEnumerable<Message> Messages { get; set; } = [];
}