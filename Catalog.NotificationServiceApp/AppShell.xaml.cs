using Catalog.NotificationServiceApp.Views;

namespace Catalog.NotificationServiceApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
        }
    }
}
