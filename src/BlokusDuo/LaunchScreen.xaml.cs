using BlokusLibrary;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace BlokusDuo;

public partial class LaunchScreen : ContentPage
{
	bool contreBot = true;
	int couleurj1 = 1;


    public LaunchScreen()
	{
		InitializeComponent();
	}

	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private void OnClickedChoosePlayer(object sender, EventArgs e)
	{
		if (contreBot)
		{
			BoutonVS.Background = Color.FromArgb("#6346cf");
			BoutonVS.Text = "VS. Joueur";
            BoutonVS.ImageSource = "joueur.png";
            contreBot = false;
		}
		else
		{
			BoutonVS.Background = Color.FromArgb("#e87917");
            BoutonVS.Text = "VS. IA";
			BoutonVS.ImageSource = "bot.png";
            contreBot = true;
		}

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