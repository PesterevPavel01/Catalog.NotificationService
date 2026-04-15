namespace Catalog.NotificationServiceApp.Models;

public class AppVersion
{
    public string Version { get; set; } = null!;

    public string Branch { get; set; } = null!;

    public string Commit { get; set; } = null!;
}
