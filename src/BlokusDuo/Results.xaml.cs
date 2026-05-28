using BlokusLibrary;

namespace BlokusDuo;

public partial class Results : ContentPage
{
    JoueurManager joueurManager;
    public Results(JoueurManager JM, Plateau P)
	{
        InitializeComponent();
        joueurManager = JM;
		BindingContext = this;
	}

    public async void OnAccueilClicked(object? source, EventArgs args)
	{
        await Navigation.PopToRootAsync();
    }
}