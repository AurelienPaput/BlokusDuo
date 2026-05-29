namespace BlokusDuo;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

	private async void OnClickedBack(object sender, EventArgs e)
	{
        await Navigation.PopAsync();
    }

    private async void OnClickedRules(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Rules());
    }
    
}