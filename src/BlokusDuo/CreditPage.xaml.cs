using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.AppCompat;

namespace BlokusDuo;

public partial class CreditPage : ContentPage
{
	public CreditPage()
	{
		InitializeComponent();
	}


	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}