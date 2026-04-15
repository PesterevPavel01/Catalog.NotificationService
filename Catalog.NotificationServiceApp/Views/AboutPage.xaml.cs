using Catalog.NotificationServiceApp.ViewModels;

namespace Catalog.NotificationServiceApp.Views;

public partial class AboutPage : ContentPage
{
    public AboutPage(AboutPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}