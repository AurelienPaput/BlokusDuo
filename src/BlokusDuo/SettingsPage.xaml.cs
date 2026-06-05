using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Application = Microsoft.Maui.Controls.Application;
using System.Linq;

namespace BlokusDuo;

public partial class SettingsPage : ContentPage
{
    private readonly PlayPage? _playPage;

    public SettingsPage()
    {
        InitializeComponent();
        PauseSection.IsVisible = false;
    }

    public SettingsPage(PlayPage playPage) : this()
    {
        _playPage = playPage;
        PauseSection.IsVisible = true;
    }

    void picker_SelectedIndexChanged(object sender, EventArgs args)
    {
        string? chosenThemeString = picker.SelectedItem as string;

        ResourceDictionary chosenTheme = chosenThemeString switch
        {
            "Sombre" => new DarkTheme(),
            "Clair" => new LightTheme(),
            _ => new LightTheme()
        };

        ICollection<ResourceDictionary>? mergedDictionaries =
            Application.Current?.Resources.MergedDictionaries;

        if (mergedDictionaries != null)
        {
            foreach (var dico in mergedDictionaries.Where(d => d is ICustomTheme).ToList())
            {
                mergedDictionaries.Remove(dico);
            }
            mergedDictionaries.Add(chosenTheme);
        }
    }

    private async void OnClickedBack(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnClickedHome(object sender, EventArgs e)
    {
        var popup = new PopUp();
        await Navigation.PushAsync(popup, false);

        bool confirm = await popup.Result;

        if (confirm)
        {
            await Navigation.PopToRootAsync();
        }
    }

    private async void OnClickedRules(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Rules());
    }

    private void OnClickedPause(object sender, EventArgs e)
    {
        if (_playPage == null) return;
        _playPage.TerminerPartie();
    }
}