using BlokusLibrary;

namespace BlokusDuo;

public partial class Results : ContentPage
{
    /// <summary>
    /// État du <see cref="Plateau"/> lorsqu'on arrive sur la page.
    /// </summary>
    public Plateau plateau {get; private init; }

    /// <summary>
    /// <see cref="Joueur"/>1 de la partie.
    /// </summary>
    public Joueur J1 { get; private init; }

    /// <summary>
    /// <see cref="Joueur"/>2 de la partie.
    /// </summary>
    public Joueur J2 { get; private init; }

    /// <summary>
    /// Temps qu'à pris la partie.
    /// </summary>
    public TimeSpan _timeGame { get; private init; }

    /// <summary>
    /// String qui s'occupe de l'affichage d'un gagnant ou d'une égalité.
    /// </summary>
    public string JGagnant { get; private init; }

    /// <summary>
    /// couleur du joueur 1.
    /// </summary>
    public Color couleur1 { get; set; }

    /// <summary>
    /// couleur du joueur 2.
    /// </summary>
    public Color couleur2 { get; set; }

    /// <summary>
    /// Liste des images des <see cref="Piece"/>s de couleur orange.
    /// </summary>
    private Dictionary<int, Image> _ImagesPiecesOrange = new();

    /// <summary>
    /// Liste des images des <see cref="Piece"/>s de couleur violet.
    /// </summary>
    private Dictionary<int, Image> _ImagesPiecesViolet = new();

    /// <summary>
    /// Temps de la partie.
    /// </summary>
    public string TimeGame
    {
        get => _timeGame.ToString(@"hh\:mm\:ss");
    }

    /// <param name="gameHistory"><see cref="GameHistory"/> qui contient les informations de la partie.</param>
    public Results(GameHistory gameHistory)
	{
        couleur1 = gameHistory.Joueur1.Couleur == 1 ? Color.FromArgb("#e87917") : Color.FromArgb("#6346cf");
        couleur2 = gameHistory.Joueur2.Couleur == 1 ? Color.FromArgb("#e87917") : Color.FromArgb("#6346cf");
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

    /// <summary>
    /// Renvoie à la page <see cref="MainPage"/>.
    /// </summary>
    public async void OnAccueilClicked(object? source, EventArgs args)
	{
        await Navigation.PopToRootAsync();
    }

    /// <summary>
    /// S'occupe de l'affichage du Joueur Gagnant.
    /// </summary>
    /// <param name="J1"><see cref="Joueur"/>1 de la partie.</param>
    /// <param name="J2"><see cref="Joueur"/>2 de la partie</param>
    /// <returns>Pseudo du <see cref="Joueur"/>1 à gagné, Pseudo du <see cref="Joueur"/>2 à gagné, ou égalité, les trois en string, selon le gagnant de la partie.</returns>
    private string Gagnant(Joueur J1, Joueur J2)
    {
        if (J1.Score > J2.Score) return $"{J1} a gagné !";
        if (J2.Score > J1.Score) return $"{J2} a gagné !";
        return "Egalité !";
    }

    /// <summary>
    /// S'occupe de l'affichage du <see cref="Plateau"/>.
    /// </summary>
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

    /// <summary>
    /// S'occupe de l'affichage 
    /// </summary>
    /// <param name="grid">Grille qui sera modifiée avec les images des <see cref="Piece"/>s.</param>
    /// <param name="joueur"><see cref="Joueur"/> dont on affiche l'inventaire.</param>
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