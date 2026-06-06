using BlokusLibrary;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace BlokusDuo;

public partial class LaunchScreen : ContentPage
{
	/// <summary>
	/// Vérifie si la partie se fait contre un <see cref="Bot"/>.
	/// </summary>
	bool contreBot = true;

	/// <summary>
	/// Vérifie la couleur pour le <see cref="Joueur"/>1.
	/// </summary>
	int couleurj1 = 1;


    public LaunchScreen()
	{
		InitializeComponent();
	}

	/// <summary>
	/// Renvoie sur la page précédente quand le bouton est cliqué.
	/// </summary>
	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	/// <summary>
	/// Modifie l'affichage de la page selon si l'utilisateur veut jouer contre un <see cref="Bot"/> ou un deuxième <see cref="Joueur"/>.
	/// </summary>
	private void OnClickedChoosePlayer(object sender, EventArgs e)
	{
		if (contreBot)
		{
			BoutonVS.Background = Color.FromArgb("#6346cf");
			BoutonVS.Text = "VS. Joueur";
            BoutonVS.ImageSource = "joueur.png";
            contreBot = false;
			NomJ2.IsVisible = true;
		}
		else
		{
			BoutonVS.Background = Color.FromArgb("#e87917");
            BoutonVS.Text = "VS. IA";
			BoutonVS.ImageSource = "bot.png";
            contreBot = true;
            NomJ2.IsVisible = false;
        }

	}

	/// <summary>
	/// Change la couleur du <see cref="Joueur"/>1 et la couleur de l'interface.
	/// </summary>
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

	/// <summary>
	/// S'occupe d'envoyer l'utilisateur sur la <see cref="PlayPage"/> selon les paramètres de partie qu'il à choisi.
	/// </summary>
	private async void OnClickedStartGame(object sender, EventArgs e)
	{
		Humain j1 = !NomJ1.Text.IsWhiteSpace() 
			? new Humain(NomJ1.Text, couleurj1) 
			: new Humain(couleurj1);


        int couleurj2 = couleurj1 == 1 ? 2 : 1;

		Joueur j2 = contreBot 
			? new Bot(couleurj2)
			: !NomJ2.Text.IsWhiteSpace() 
				? new Humain(NomJ2.Text, couleurj2)
				: new Humain(couleurj2);
		Plateau plateau = new Plateau();
		TimeSpan duree = new TimeSpan();
		GameHistory partie = new GameHistory(duree, plateau, j1, j2);
        await Navigation.PushAsync(new PlayPage(partie));
        
    }


}