using BlokusLibrary;
using Persistance;

namespace BlokusDuo;

public partial class HistoryPage : ContentPage
{
    private readonly Chargement _chargement = new Chargement();
    private readonly ChargementStub _stub = new ChargementStub();
    private List<GameHistory> _historique;
    private Plateau plateau;

    private Dictionary<int, Image> _ImagesPiecesOrange = new();
    private Dictionary<int, Image> _ImagesPiecesViolet = new();
    public HistoryPage()
    {
        InitializeComponent();

        _historique = _chargement.ChargementGameHistory();
        if (_historique.Count == 0)
            _historique = _stub.ChargementGameHistory();
        _historique.Reverse();
        AfficherHistorique();
    }

    private async void OnAcceuilClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnSettingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }

    private void AfficherHistorique()
    {
        labelAucunePartie.IsVisible = false;

        foreach (var item in _historique)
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