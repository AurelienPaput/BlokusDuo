namespace BlokusDuo
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnClickedLaunch(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new LaunchScreen());
        }

        private async void OnClickedRules(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new Rules());
        }

        private async void OnClickedCredits(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new CreditPage());
        }

        private async void OnClickedHistory(object? source, EventArgs args)
        {
            await Navigation.PushAsync(new HistoryPage());
        } 

        private async void OnClickedSettings(object? source, EventArgs args)
        {
            await Navigation.PushModalAsync(new SettingsPage());
        }
    }
}
