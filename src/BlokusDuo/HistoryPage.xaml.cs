namespace BlokusDuo;

public partial class HistoryPage : ContentPage
{
	public HistoryPage()
	{
        InitializeComponent();
	}

	private async void OnAcceuilClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void OnSettingClicked(object sender, EventArgs e)
	{
		await Navigation.PushModalAsync(new SettingsPage());
	}
}