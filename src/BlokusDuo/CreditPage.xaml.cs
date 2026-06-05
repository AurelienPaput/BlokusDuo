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
        Au++;
        EasterEgg1();
    }

    private void OnClickedElouan(object sender, EventArgs e)
    {
        El++;
        EasterEgg1();
    }

    private void OnClickedMathis(object sender, EventArgs e)
    {
        Ma++;
        EasterEgg1();
    }

    private void OnClickedAlexis(object sender, EventArgs e)
    {
        Al++;
        EasterEgg1();
    }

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