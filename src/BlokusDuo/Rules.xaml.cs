namespace BlokusDuo;

public partial class Rules : ContentPage
{
	public Rules()
	{
		InitializeComponent();
	}
    private async void OnRetourClicked(object? source, EventArgs args)
    {
        await Navigation.PopAsync();
    }
}