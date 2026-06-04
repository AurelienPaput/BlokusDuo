using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.AppCompat;

namespace BlokusDuo;

public partial class CreditPage : ContentPage
{

    private int Au { get; set; }
    private int El { get; set; }
    private int Ma { get; set; }
    private int Al { get; set; }
    public CreditPage()
	{
		InitializeComponent();
	}


	private async void OnClickedBack(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

    private void OnClickedAurelien(object sender, EventArgs e)
    {
        if (Au == 1) Au--;
        Au++;
        EasterEgg1();
    }

    private void OnClickedElouan(object sender, EventArgs e)
    {
        if (El == 1) El--;
        El++;
        EasterEgg1();
    }

    private void OnClickedMathis(object sender, EventArgs e)
    {
        if (Ma == 1) Ma--;
        Ma++;
        EasterEgg1();
    }

    private void OnClickedAlexis(object sender, EventArgs e)
    {
        if (Al == 1) Al--;
        Al++;
        EasterEgg1();
    }

    private void EasterEgg1()
    {
        if (Au > 0 && El > 0 && Ma > 0 && Al > 0) easterEgg.IsVisible = true;
        easterEgg.IsVisible = false;
    }
}