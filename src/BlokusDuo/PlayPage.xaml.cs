using BlokusLibrary;

namespace BlokusDuo;

public partial class PlayPage : ContentPage
{
	public Plateau plateau { get; } = new Plateau();
	public PlayPage()
	{
		InitializeComponent();
        BindingContext = this;
    }
}