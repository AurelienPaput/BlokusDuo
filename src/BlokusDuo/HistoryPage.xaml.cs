using BlokusLibrary;
using Persistance;

namespace BlokusDuo;

public partial class HistoryPage : ContentPage
{
    private Chargement _chargement = new Chargement();
    public HistoryPage()
	{
        InitializeComponent();
        _historique = _save.LoadHistory();
        AfficherHistorique();
    }

	private async void OnAcceuilClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void OnSettingClicked(object sender, EventArgs e)
	{
		await Navigation.PushModalAsync(new SettingsPage());
	}
    private void AfficherHistorique()
    {
        historiqueList.ItemsSource = _historique;
    }
}