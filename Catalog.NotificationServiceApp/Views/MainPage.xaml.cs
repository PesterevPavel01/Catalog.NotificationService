using Catalog.NotificationServiceApp.Application.Messages;
using Catalog.NotificationServiceApp.ViewModels;
using CommunityToolkit.Mvvm.Messaging;

namespace Catalog.NotificationServiceApp.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel mainPageViewModel)
        {
            InitializeComponent();
            BindingContext = mainPageViewModel;
            RegisterMessages();

        }

        private void RegisterMessages() 
        {
            WeakReferenceMessenger.Default.Register<ItemsContentChangedEvent>(this, (r, message) =>
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    // Небольшая задержка для завершения рендеринга
                    await Task.Delay(50);

                    if (MessagesCollectionView?.ItemsSource is IEnumerable<object> items && items.Any())
                    {
                        MessagesCollectionView.ScrollTo(0, position: ScrollToPosition.Start, animate: true);
                    }
                });
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            UnregisterMessages();
        }

        private void UnregisterMessages()
        {
            WeakReferenceMessenger.Default.Unregister<ItemsContentChangedEvent>(this);
        }
    }
}
