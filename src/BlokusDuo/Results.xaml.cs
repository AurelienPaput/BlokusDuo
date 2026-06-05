using BlokusLibrary;

namespace BlokusDuo;

public partial class Results : ContentPage
{
    public Plateau plateau {get; private init; }
    public Joueur J1 { get; private init; }
    public Joueur J2 { get; private init; }

    public TimeSpan _timeGame { get; private init; }

    public string JGagnant { get; private init; }

    private Dictionary<int, Image> _ImagesPiecesOrange = new();
    private Dictionary<int, Image> _ImagesPiecesViolet = new();

    public string TimeGame
    {
        get => _timeGame.ToString(@"hh\:mm\:ss");
    }

    public Results(GameHistory gameHistory)
	{
        InitializeComponent();

        J1 = gameHistory.Joueur1;
        J2 = gameHistory.Joueur2;
        plateau = gameHistory.plateau;
        _timeGame = gameHistory.Duree;
        JGagnant = Gagnant(J1,J2);

        BindingContext = this;
        BuildAffichage(GridPiecesOrange, J1);
        BuildAffichage(GridPiecesViolet, J2);
        BuildPlateau();

	}

    public async void OnAccueilClicked(object? source, EventArgs args)
	{
        await Navigation.PopToRootAsync();
    }
    private string Gagnant(Joueur J1, Joueur J2)
    {
        if (J1.Score > J2.Score) return $"{J1} a gagné !";
        if (J2.Score > J1.Score) return $"{J2} a gagné !";
        return "Egalité !";
    }
    private void BuildPlateau()
    {
        for (int row = 0; row < 14; row++)
            for (int col = 0; col < 14; col++)
            {
                var cell = plateau.Cells.First(c => c.Row == row && c.Column == col);

                var box = new BoxView();
                box.SetBinding(BoxView.ColorProperty, new Binding("Value", converter: new CelluleColorConverter()));
                box.BindingContext = cell;

                Grid.SetRow(box, col);
                Grid.SetColumn(box, row);
                PlateauGrid.Children.Add(box);
            }
    }

    private void BuildAffichage(Grid grid, Joueur joueur)
    {
        int nbLignes = (int)(joueur.Inventaire.Count / 3.0);
        if (joueur.Inventaire.Count % 3 > 0) nbLignes += 1;
        for (int i = 0; i < nbLignes; i++)
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });

        for (int i = 0; i < joueur.Inventaire.Count; i++)
        {
            int row = i / 3;
            int col = i % 3;
            var img = new Image();
            img.SetBinding(Image.SourceProperty,
                new Binding(".", converter: new ImageInButtonConverter()));
            img.BindingContext = joueur.Inventaire[i];
            img.WidthRequest = 60;
            img.HeightRequest = 60;
            Grid.SetRow(img, row);
            Grid.SetColumn(img, col);
            grid.Children.Add(img);


            if (joueur.Couleur == 1)
                _ImagesPiecesOrange[joueur.Inventaire[i].Id] = img;
            else
                _ImagesPiecesViolet[joueur.Inventaire[i].Id] = img;
        }
    }
}