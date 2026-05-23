using BlokusLibrary;

namespace BlokusDuo;

public partial class PlayPage : ContentPage
{
    public Plateau plateau { get; } = new Plateau();
    public Humain J1 { get; } = new Humain(1);
    public Humain J2 { get; } = new Humain(2);
    public Piece? PieceSelectionnee { get; set; }

    private int _nbtour=0;

    public PlayPage()
    {
        InitializeComponent();
        BindingContext = this;
        BuildAffichage(GridPiecesOrange, J1);
        BuildAffichage(GridPiecesViolet, J2);
    }

    private void BuildAffichage(Grid grid, Humain joueur)
    {
        int nbLignes = (int)Math.Ceiling(joueur.Inventaire.Count / 3.0);
        for (int i = 0; i < nbLignes; i++)
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });

        for (int i = 0; i < joueur.Inventaire.Count; i++)
        {
            int row = i / 3;
            int col = i % 3;
            var btn = new Button();
            btn.SetBinding(Button.ImageSourceProperty,
                new Binding(".", converter: new ImageInButtonConverter()));
            btn.BindingContext = joueur.Inventaire[i];
            btn.Clicked += PieceCliked;
            Grid.SetRow(btn, row);
            Grid.SetColumn(btn, col);
            grid.Children.Add(btn);
        }
    }

    private void PieceCliked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        PieceSelectionnee = (Piece)btn.BindingContext;
        string couleur = PieceSelectionnee.Couleur == 1 ? "orange" : "violet";
        PieceA.Source = $"piece{PieceSelectionnee.Id}{couleur}.png";
        PieceA.Rotation = 0;
        PieceA.ScaleX = 1;
        PieceA.ScaleY = 1;
        _nbtour = 0;
    }
    private void TournerGaucheCliked(object sender, EventArgs e)
    {
        if (PieceSelectionnee == null) return;
        PieceSelectionnee.SeFaireTourner();
        PieceA.Rotation -= 90;
        _nbtour++;
    }

    private void RetournerCliked(object sender, EventArgs e)
    {
        if (PieceSelectionnee == null) return;
        PieceSelectionnee.RetournerPiece();
        if (_nbtour%2==1 || _nbtour % 2 == -1) PieceA.ScaleY *= -1;
        else PieceA.ScaleX *= -1;
    }

    private void TournerDroiteCliked(object sender, EventArgs e)
    {
        if (PieceSelectionnee == null) return;
        for (int i = 0; i < 3; i++)
            PieceSelectionnee.SeFaireTourner();
        PieceA.Rotation += 90;
        _nbtour--;
    }
}