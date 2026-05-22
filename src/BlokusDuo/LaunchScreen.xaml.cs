namespace BlokusDuo;

public partial class LaunchScreen : ContentPage
{
	bool contreBot = false;
	int couleur = 1;

	public LaunchScreen()
	{
		InitializeComponent();
	}

	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private void OnClickedChooseBot(object sender, EventArgs e)
	{
		contreBot = true;
	}

    private void OnClickedChooseHuman(object sender, EventArgs e)
    {
        contreBot = false;
    }

	private void OnClickedChangeColor(object sender, EventArgs e)
	{
		if (couleur == 1)
		{
			couleur = 2;
		}
		else
		{
			couleur = 1;
		}
	}

	private void OnClickedStartGame(object sender, EventArgs e)
	{
		return;
		/*
		Ici, il faudrait que le click de StartGame :
			- Prenne les valeurs qui ont été choisies par le/les joueurs
			- Lancer LancerPartie avec les éléments qui ont été choisis
			- Switch sur la page PlayPage qui à reçue les valeurs qui ont été choisies pour lancer Partie.
		*/
	}


}