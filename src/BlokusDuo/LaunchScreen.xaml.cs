using BlokusLibrary;
using System.Security.Cryptography.X509Certificates;

namespace BlokusDuo;

public partial class LaunchScreen : ContentPage
{
	bool contreBot = false;
	int couleurj1 = 1;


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
		if (couleurj1 == 1)
		{
            BoutonCouleur.Background = Color.FromArgb("#6346cf");
            couleurj1 = 2;
		}
		else
		{
            BoutonCouleur.Background = Color.FromArgb("#e87917");
            couleurj1 = 1;
		}
	}

	private async void OnClickedStartGame(object sender, EventArgs e)
	{
		Humain j1 = new Humain(couleurj1);
		int couleurj2 = couleurj1 == 1 ? 2 : 1;
		Joueur j2 = contreBot == true ? new Bot(couleurj2) : new Humain(couleurj2);

        await Navigation.PushModalAsync(new PlayPage(j1,j2));
        
    }


}