using BlokusLibrary;

namespace BlokusDuo;

public partial class PlayPage : ContentPage
{
	public Plateau plateau { get; } = new Plateau();
    public Humain J1 { get; } = new Humain(1);

    public PlayPage()
	{
        InitializeComponent();
        BindingContext = this;
        BuildAffichage();
    }


    private void BuildAffichage()
    {
        ButtonPieceAffichageOrange.ItemsSource=J1.Inventaire;
    }
    private void PieceCliked(object sender, EventArgs e)
    {

    }
}