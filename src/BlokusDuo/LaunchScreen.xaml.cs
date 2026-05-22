namespace BlokusDuo;

public partial class LaunchScreen : ContentPage
{
	public LaunchScreen()
	{
		InitializeComponent();
	}

	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

}