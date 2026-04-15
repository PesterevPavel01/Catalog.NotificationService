namespace Catalog.NotificationServiceApp.Models;

public sealed class Message
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Title { get; set; }
    public DateTime CreatedAt { get; set; }
    public required string Content { get; set; }

    public DateTime CreatedAtLocal => DateTime
        .SpecifyKind(CreatedAt, DateTimeKind.Utc)
        .ToLocalTime();
}