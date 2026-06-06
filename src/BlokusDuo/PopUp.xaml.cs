namespace BlokusDuo;

public partial class PopUp : ContentPage
{
    private readonly TaskCompletionSource<bool> _tcs = new();
    public Task<bool> Result => _tcs.Task;

    public PopUp()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Fait l'action liée au choix de l'utilisateur (Oui).
    /// </summary>
    private async void OnClickedYes(object sender, EventArgs e)
    {
        _tcs.SetResult(true);
        await Navigation.PopToRootAsync(false);
    }

    /// <summary>
    /// Fait l'action liée au choix de l'utilisateur (non).
    /// </summary>
    private async void OnClickedNo(object sender, EventArgs e)
    {
        _tcs.SetResult(false);
        await Navigation.PopAsync(false);
    }
}