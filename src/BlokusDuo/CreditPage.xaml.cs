using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.AppCompat;

namespace BlokusDuo;

public partial class CreditPage : ContentPage
{
    /// <summary>
    /// Valeur pour l'Easter Egg.
    /// </summary>
    private int Au { get; set; }
    /// <summary>
    /// Valeur pour l'Easter Egg.
    /// </summary>
    private int El { get; set; }
    /// <summary>
    /// Valeur pour l'Easter Egg.
    /// </summary>
    private int Ma { get; set; }
    /// <summary>
    /// Valeur pour l'Easter Egg.
    /// </summary>
    private int Al { get; set; }
    public CreditPage()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Renvoie sur la pâge précendente.
    /// </summary>
	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

    /// <summary>
    /// Active une partie de l'EasterEgg de la page.
    /// </summary>
    private void OnClickedAurelien(object sender, EventArgs e)
    {
        Au++;
        EasterEgg1();
    }

    /// <summary>
    /// Active une partie de l'EasterEgg de la page.
    /// </summary>
    private void OnClickedElouan(object sender, EventArgs e)
    {
        El++;
        EasterEgg1();
    }

    /// <summary>
    /// Active une partie de l'EasterEgg de la page.
    /// </summary>
    private void OnClickedMathis(object sender, EventArgs e)
    {
        Ma++;
        EasterEgg1();
    }

    /// <summary>
    /// Active une partie de l'EasterEgg de la page.
    /// </summary>
    private void OnClickedAlexis(object sender, EventArgs e)
    {
        Al++;
        EasterEgg1();
    }

    /// <summary>
    /// EasterEgg de la page.
    /// </summary>
    private void EasterEgg1()
    {
        if (Au == 1 && El == 1 && Ma == 1 && Al == 1)
        {
            easterEgg.IsVisible = true;
            ContreEasterEgg.IsVisible = false;
        }
        else
        {
            easterEgg.IsVisible = false;
            ContreEasterEgg.IsVisible = true;
        }
    }
}