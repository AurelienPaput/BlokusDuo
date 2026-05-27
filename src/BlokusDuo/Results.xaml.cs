using BlokusLibrary;

namespace BlokusDuo;

public partial class Results : ContentPage
{
	JoueurManager JoueurManager;
	Joueur Joueur1 = new Joueur(1);
    Joueur Joueur2 = new Joueur(2);
    public Results(JoueurManager JM)
	{
        InitializeComponent();
        JoueurManager = new JoueurManager(Joueur1, Joueur2);
		BindingContext = this;
	}

    public async void OnAccueilClicked(object? source, EventArgs args)
	{
        await Navigation.PopToRootAsync();
    }
}