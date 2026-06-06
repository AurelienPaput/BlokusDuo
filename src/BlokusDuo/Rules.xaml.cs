namespace BlokusDuo;

public partial class Rules : ContentPage
{
	public Rules()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Renvoie sur la page précédente.
    /// </summary>
    private async void OnRetourClicked(object? source, EventArgs args)
    {
        await Navigation.PopAsync();
    }
}