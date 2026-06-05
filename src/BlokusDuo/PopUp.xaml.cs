namespace BlokusDuo;

public partial class PopUp : ContentPage
{
    private readonly TaskCompletionSource<bool> _tcs = new();
    public Task<bool> Result => _tcs.Task;

    public PopUp()
    {
        InitializeComponent();
    }

    private async void OnClickedYes(object sender, EventArgs e)
    {
        _tcs.SetResult(true);
        await Navigation.PopToRootAsync(false);
    }

    private async void OnClickedNo(object sender, EventArgs e)
    {
        _tcs.SetResult(false);
        await Navigation.PopAsync(false);
    }
}