using BlokusLibrary;
using Persistance;

namespace BlokusDuo;

public partial class HistoryPage : ContentPage
{
    /// <summary>
    /// Plateau pour l'affichage des plateaux dans l'historique.
    /// </summary>
    private Plateau plateau;

    /// <summary>
    /// Images des pièces Oranges.
    /// </summary>
    private Dictionary<int, Image> _ImagesPiecesOrange = new();

    /// <summary>
    /// Images des pièces Violettes.
    /// </summary>
    private Dictionary<int, Image> _ImagesPiecesViolet = new();

    public HistoryPage()
    {
        InitializeComponent();
        AfficherHistorique();
    }

    /// <summary>
    /// Renvoie à la page <see cref="MainPage"/>.
    /// </summary>
    private async void OnAcceuilClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    /// <summary>
    /// Envoie sur la page <see cref="SettingsPage">.
    /// </summary>
    private async void OnSettingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }

    /// <summary>
    /// Affichage de l'historique dans la page.
    /// </summary>
    private void AfficherHistorique()
    {
        var appShell = (AppShell)Shell.Current;
        labelAucunePartie.IsVisible = false;

        foreach (var item in appShell.Historique)
        {
            var grid = new Grid
            {
                Padding = new Thickness(16, 10),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(140) },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };

            grid.Children.Add(new Label
            {
                Text = item.Duree.ToString(@"hh\:mm\:ss"),
                TextColor = Colors.Black
            });

            var labelJoueurs = new Label
            {
                Text = $"{item.Joueur1} / {item.Joueur2}",
                TextColor = Colors.Black
            };
            Grid.SetColumn(labelJoueurs, 1);
            grid.Children.Add(labelJoueurs);

            var labelFleche = new Label
            {
                Text = "›",
                FontSize = 18,
                TextColor = Colors.Black,
                Margin = new Thickness(0, 0, 4, 0)
            };
            Grid.SetColumn(labelFleche, 2);
            grid.Children.Add(labelFleche);

            var tap = new TapGestureRecognizer();
            var captured = item;
            tap.Tapped += (s, e) => AfficherDetail(captured);
            grid.GestureRecognizers.Add(tap);

            listeContainer.Children.Add(grid);
        }
    }

    /// <summary>
    /// Affichage des details d'une partie sélectionnée dans l'historique.
    /// </summary>
    /// <param name="selected"><see cref="GameHistory"/> qui est sélectionné pour l'affichage de la partie.</param>
    private void AfficherDetail(GameHistory selected)
    {
        detailBorder.IsVisible = true;
        labelAucuneSelection.IsVisible = false;

        labelDuree.Text = $"Durée : {selected.Duree:hh\\:mm\\:ss}";
        labelJoueur1Score.Text = $"{selected.Joueur1} — {selected.Joueur1.Score} pts";
        labelJoueur2Score.Text = $"{selected.Joueur2} — {selected.Joueur2.Score} pts";

        if (selected.Joueur1.Score > selected.Joueur2.Score)
            labelGagnant.Text = $"🏆 Gagnant : {selected.Joueur1}";
        else if (selected.Joueur2.Score > selected.Joueur1.Score)
            labelGagnant.Text = $"🏆 Gagnant : {selected.Joueur2}";
        else
            labelGagnant.Text = "Égalité !";

        labelPiecesRestantes.Text =
            $"Pièces restantes : {selected.Joueur1} {selected.Joueur1.Inventaire.Count} / " +
            $"{selected.Joueur2} {selected.Joueur2.Inventaire.Count}";
        plateau = selected.plateau;
        PlateauGrid.Children.Clear();
        GridPiecesOrange.Children.Clear();
        GridPiecesOrange.RowDefinitions.Clear();
        GridPiecesViolet.Children.Clear();
        GridPiecesViolet.RowDefinitions.Clear();
        BuildAffichage(GridPiecesOrange, selected.Joueur1);
        BuildAffichage(GridPiecesViolet, selected.Joueur2);
        BuildPlateau(); 
    }

    /// <summary>
    /// Affichage des <see cref="Piece"/>s d'un <see cref="Joueur"/> dans l'historique.
    /// </summary>
    /// <param name="grid">Grille qui sera modifiée avec l'affichage des <see cref="Piece"/>s.</param>
    /// <param name="joueur"><see cref="Joueur"/> dont on veut voir les <see cref="Piece"/>s.</param>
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
            img.WidthRequest = 50;
            img.HeightRequest = 50;
            Grid.SetRow(img, row);
            Grid.SetColumn(img, col);
            grid.Children.Add(img);


            if (joueur.Couleur == 1)
                 _ImagesPiecesOrange[joueur.Inventaire[i].Id] = img;
            else
                _ImagesPiecesViolet[joueur.Inventaire[i].Id] = img;
        }
    }

    /// <summary>
    /// Affichage d'un plateau de jeu dans l'historique.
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
}