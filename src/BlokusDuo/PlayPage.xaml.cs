using BlokusLibrary;
using System.Drawing;
using System.IO.Pipelines;
using Persistance;

namespace BlokusDuo;

public partial class PlayPage : ContentPage
{
    public Plateau plateau { get; }
    public JoueurManager JoueurManager { get; private set; }
    public Joueur J1 { get; private set; }
    public Joueur J2 { get; private set; }

    GameHistory gameHistory; 
    public Piece? PieceSelectionnee { get; set; }
    private int _nbtour = 0;
    private List<(int X, int Y)> _etatOriginalPiece = new();

    private Dictionary<int, Button> _boutonsPiecesOrange = new();
    private Dictionary<int, Button> _boutonsPiecesViolet = new();

    private readonly DateTime startTime;
    private TimeSpan TimeGame;
    private TimeSpan Duree;

    public PlayPage(GameHistory partie)
    {
        InitializeComponent();
        J1 = partie.Joueur1;
        J2 = partie.Joueur2;
        plateau = partie.plateau;
        JoueurManager = new JoueurManager(J1, J2, partie.JoueurCourantIndex);
        BindingContext = this;
        BuildAffichage(GridPiecesOrange, J1);
        BuildAffichage(GridPiecesViolet, J2);
        BuildPlateau();
        Duree = partie.Duree;
        startTime = DateTime.Now;
    }

    private async void OnClickedSettings(object? source, EventArgs args)
    {
        await Navigation.PushAsync(new SettingsPage(this));
    }

    // affichage

    private void BuildAffichage(Grid grid, Joueur joueur)
    {
        int nbLignes = (int)(21 / 3.0);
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

            
            if (joueur.Couleur == 1)
                _boutonsPiecesOrange[joueur.Inventaire[i].Id] = btn;
            else
                _boutonsPiecesViolet[joueur.Inventaire[i].Id] = btn;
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

                int r = row, c2 = col;
                var tap = new TapGestureRecognizer();
                tap.Tapped += (s, e) => CelluleCliquee(r, c2);
                box.GestureRecognizers.Add(tap);

                Grid.SetRow(box, col);
                Grid.SetColumn(box, row);
                PlateauGrid.Children.Add(box);
            }
    }

    private void ColorerBoutonPiece(Piece piece, Microsoft.Maui.Graphics.Color color,bool desactiver)
    {
        var dico = piece.Couleur == 1 ? _boutonsPiecesOrange : _boutonsPiecesViolet;
        if (dico.TryGetValue(piece.Id, out Button btn))
        {
            btn.IsEnabled = !desactiver; //car false pour desactiver (dans le boutton) mais en parametre true pour desactiver
            btn.Background = color;
        }
    }

    private void ColoreToutInventaire(Microsoft.Maui.Graphics.Color color)
    {
        foreach (Piece p in JoueurManager.JoueurCourant.Inventaire)
        {
            ColorerBoutonPiece(p, color,false);
        }
    }

    // Sélection de la pièce

    private void PieceCliked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        Piece piece = (Piece)btn.BindingContext;

        if (piece.Couleur != JoueurManager.JoueurCourant.Couleur) return;
        if (!JoueurManager.JoueurCourant.Inventaire.Contains(piece)) return;

        // Reset la pièce précédente
        if (PieceSelectionnee != null && PieceSelectionnee != piece)
            ResetPieceSelectionnee();

        // Sauvegarde l'état actuel de la nouvelle pièce
        _etatOriginalPiece = piece.LesCellules.Select(p => (p.X, p.Y)).ToList();

        PieceSelectionnee = piece;
        string couleur = piece.Couleur == 1 ? "orange" : "violet";
        PieceA.Source = $"piece{piece.Id}{couleur}.png";
        PieceA.Rotation = 0;
        PieceA.ScaleX = 1;
        PieceA.ScaleY = 1;
        _nbtour = 0;
    }

    // mouvement de la pièce

    private void ResetPieceSelectionnee()
    {
        if (PieceSelectionnee == null) return;
        for (int i = 0; i < PieceSelectionnee.LesCellules.Count; i++)
            PieceSelectionnee.LesCellules[i].SetNewPosition(_etatOriginalPiece[i].X, _etatOriginalPiece[i].Y);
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
        if (_nbtour % 2 == 1 || _nbtour % 2 == -1) PieceA.ScaleY *= -1;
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

    // place la pièce

    private void CelluleCliquee(int row, int col)
    {
        if (!PeutJouer()) return;

        var position = new Position(row, col);
        if (!PlacerPiece(position)) return;

        PasserAuJoueurSuivant();
    }

    private bool PeutJouer()
    {
        return PieceSelectionnee != null &&
               PieceSelectionnee.Couleur == JoueurManager.JoueurCourant.Couleur;
    }

    private bool PlacerPiece(Position position)
    {
        if (!plateau.RecevoirPiece(PieceSelectionnee, position)) return false;

        plateau.PlacementPiece(PieceSelectionnee, position);
        JoueurManager.JoueurCourant.RetirerPiece(PieceSelectionnee);
        ColorerBoutonPiece(PieceSelectionnee, Colors.DarkGray, true);
        PieceSelectionnee = null;
        PieceA.Source = null;
        return true;
    }

    private void PasserAuJoueurSuivant()
    {
        ChangerJoueur();

        if (JoueurManager.EstBlocke(plateau))
        {
            ChangerJoueur();
            if (JoueurManager.EstBlocke(plateau))
            {
                TerminerPartie();
                return;
            }
        }

        if (JoueurManager.JoueurCourant is Bot bot)
            GererTourBot(bot);
    }

    private void ChangerJoueur()
    {
        ColoreToutInventaire(Colors.DarkSlateGray);
        JoueurManager.ChangerDeJoueur();
        ColoreToutInventaire(Colors.Transparent);
    }

    private async Task GererTourBot(Bot bot)
    {
        await Task.Delay(1000);
        PieceSelectionnee=bot.JouerUnTour(plateau);
        ColorerBoutonPiece(PieceSelectionnee, Colors.DarkGray, true);
        ChangerJoueur();

        if (!JoueurManager.EstBlocke(plateau)) return;

        ChangerJoueur();
        while (!JoueurManager.EstBlocke(plateau))
        {
            await Task.Delay(1000);
            PieceSelectionnee=bot.JouerUnTour(plateau);
            ColorerBoutonPiece(PieceSelectionnee, Colors.DarkGray, true);
        }

        TerminerPartie();
    }

    public void TerminerPartie()
    {
        var appShell = (AppShell)Shell.Current;
        TimeGame = Duree + (DateTime.Now - startTime);
        gameHistory = new GameHistory(TimeGame, plateau, JoueurManager.Joueur1, JoueurManager.Joueur2,JoueurManager.JoueurCourant == JoueurManager.Joueur1 ? 0 : 1); 
        appShell.AjouterPartie(gameHistory);
        FinDePartie();
    }


    //navigation

    private async void FinDePartie()
    {
        await Navigation.PushAsync(new Results(gameHistory));
    }

    private async void OnClickedSetting(object? source, EventArgs args)
    {
        await Navigation.PushAsync(new SettingsPage(this));
    }
}