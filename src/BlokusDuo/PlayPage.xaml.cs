using BlokusLibrary;
using System.Drawing;
using Color = Microsoft.Maui.Graphics.Color;
using System.IO.Pipelines;
using Persistance;

namespace BlokusDuo;

public partial class PlayPage : ContentPage
{
    /// <summary>
    /// <see cref="Plateau"> de jeu.
    /// </summary>
    public Plateau plateau { get; }

    /// <summary>
    /// couleur du joueur 1.
    /// </summary>
    public Color couleur1 { get; set; }

    /// <summary>
    /// couleur du joueur 2.
    /// </summary>
    public Color couleur2 { get; set; }

    /// <summary>
    /// Gestionnaire des <see cref="Joueur"/>.
    /// </summary>
    public JoueurManager JoueurManager { get; private set; }

    /// <summary>
    /// <see cref="Joueur"/>1 de la partie.
    /// </summary>
    public Joueur J1 { get; private set; }

    /// <summary>
    /// <see cref="Joueur"/>2 de la partie.
    /// </summary>
    public Joueur J2 { get; private set; }

    /// <summary>
    /// <see cref="GameHistory"/> dans lequel sera enregistré la partie à la fin.
    /// </summary>
    GameHistory gameHistory; 

    /// <summary>
    /// Valeur pour savoir quelle <see cref="Piece"> sélectionnée pour l'affichage.
    /// </summary>
    public Piece? PieceSelectionnee { get; set; }

    /// <summary>
    /// Nombre de rotations qu'à fait la pièce.
    /// </summary>
    private int _nbtour = 0;

    /// <summary>
    /// Liste des états originaux des <see cref="Piece"/>s.
    /// </summary>
    private List<(int X, int Y)> _etatOriginalPiece = new();

    /// <summary>
    /// Liste des images des <see cref="Piece"/>s oranges.
    /// </summary>
    private Dictionary<int, Button> _boutonsPiecesOrange = new();
    
    /// <summary>
    /// Liste des images des <see cref="Piece"/>s oranges.
    /// </summary>
    private Dictionary<int, Button> _boutonsPiecesViolet = new();

    /// <summary>
    /// Heure de début de la partie.
    /// </summary>
    private readonly DateTime startTime;

    /// <summary>
    /// Sert au cas ou on reprend une partie non finie.
    /// </summary>

    private TimeSpan TimeGame;

    /// <summary>
    /// Durée de la partie.
    /// </summary>
    
    private TimeSpan Duree;


    /// <param name="partie"><see cref="GameHistory"/> contenant tout les settings nécéssaires pour commencer une partie.</param>
    public PlayPage(GameHistory partie)
    {
        couleur1 = partie.Joueur1.Couleur == 1 ? Color.FromArgb("#e87917") : Color.FromArgb("#6346cf");
        couleur2 = partie.Joueur2.Couleur == 1 ? Color.FromArgb("#e87917") : Color.FromArgb("#6346cf");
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

    /// <summary>
    /// Envoie sur la page <see cref="SettingsPage"/>.
    /// </summary>
    private async void OnClickedSettings(object? source, EventArgs args)
    {
        await Navigation.PushAsync(new SettingsPage(this));
    }


    /// <summary>
    /// Affichage des boutons des <see cref="Piece">s des <see cref="Joueur"/>s.
    /// </summary>
    /// <param name="grid">Grille qui sera modifiée pour contenir les boutons.</param>
    /// <param name="joueur"><see cref="Joueur"/> dont on veut afficher les <see cref="Piece"/>s.</param>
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

    /// <summary>
    /// Affichage du <see cref="Plateau"/> de jeu.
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

                int r = row, c2 = col;
                var tap = new TapGestureRecognizer();
                tap.Tapped += (s, e) => CelluleCliquee(r, c2);
                box.GestureRecognizers.Add(tap);

                Grid.SetRow(box, col);
                Grid.SetColumn(box, row);
                PlateauGrid.Children.Add(box);
            }
    }

    /// <summary>
    /// Change la couleur des boutons et leur fonctionalité en jeu.
    /// </summary>
    /// <param name="piece"><see cref="Piece"/> dont la couleur est prise en compte.</param>
    /// <param name="color">Couleur qui va être choisie pour le changement.</param>
    /// <param name="desactiver">Exprime si le bouton peut encor être utilisé ou non.</param>
    private void ColorerBoutonPiece(Piece piece, Microsoft.Maui.Graphics.Color color,bool desactiver)
    {
        var dico = piece.Couleur == 1 ? _boutonsPiecesOrange : _boutonsPiecesViolet;
        if (dico.TryGetValue(piece.Id, out Button btn))
        {
            btn.IsEnabled = !desactiver; //car false pour desactiver (dans le boutton) mais en parametre true pour desactiver
            btn.Background = color;
        }
    }

    /// <summary>
    /// Change la couleur de touts les boutons de l'inventaire pour aider l'utilisateur à comprendre qui joue.
    /// </summary>
    /// <param name="color">Couleur qui va être choisie pour le changement.</param>
    private void ColoreToutInventaire(Microsoft.Maui.Graphics.Color color)
    {
        foreach (Piece p in JoueurManager.JoueurCourant.Inventaire)
        {
            ColorerBoutonPiece(p, color,false);
        }
    }

    // Sélection de la pièce

    /// <summary>
    /// Effectue les actions liées au click d'un bouton pour choisir une <see cref="Piece"/>.
    /// </summary>
    private void PieceCliked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        Piece piece = (Piece)btn.BindingContext;

        if (piece.Couleur != JoueurManager.JoueurCourant.Couleur) return;
        if (!JoueurManager.JoueurCourant.Inventaire.Contains(piece)) return;

        // Reset la pièce précédente
        if (PieceSelectionnee != null && PieceSelectionnee != piece)
            ResetPieceSelectionnee();

        // Reset la pièce actuelle si on re-clique dessus après l'avoir tournée
        if (PieceSelectionnee == piece && _etatOriginalPiece.Count == piece.LesCellules.Count)
        {
            for (int i = 0; i < piece.LesCellules.Count; i++)
                piece.LesCellules[i].SetNewPosition(_etatOriginalPiece[i].X, _etatOriginalPiece[i].Y);
        }

        // Sauvegarde APRÈS le reset → état de base garanti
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

    /// <summary>
    /// S'assure que la pièce choisie n'est pas laisée tournée dans un sens contraire à celui de l'image.
    /// </summary>
    private void ResetPieceSelectionnee()
    {
        if (PieceSelectionnee == null) return;
        if (_etatOriginalPiece.Count == 0) return; 
        for (int i = 0; i < PieceSelectionnee.LesCellules.Count; i++)
            PieceSelectionnee.LesCellules[i].SetNewPosition(_etatOriginalPiece[i].X, _etatOriginalPiece[i].Y);
    }

    /// <summary>
    /// Tourne la <see cref="Piece"/> sur la gauche lors du click du bouton.
    /// </summary>
    private void TournerGaucheCliked(object sender, EventArgs e)
    {
        if (PieceSelectionnee == null) return;
        PieceSelectionnee.SeFaireTourner();
        PieceA.Rotation -= 90;
        _nbtour++;
    }

    /// <summary>
    /// Pivote la <see cref="Piece"/> lors du click du bouton.
    /// </summary>
    private void RetournerCliked(object sender, EventArgs e)
    {
        if (PieceSelectionnee == null) return;
        PieceSelectionnee.RetournerPiece();
        if (_nbtour % 2 == 1 || _nbtour % 2 == -1) PieceA.ScaleY *= -1;
        else PieceA.ScaleX *= -1;
    }

    /// <summary>
    /// Tourne la <see cref="Piece"/> sur la droite lors du click du bouton.
    /// </summary>
    private void TournerDroiteCliked(object sender, EventArgs e)
    {
        if (PieceSelectionnee == null) return;
        for (int i = 0; i < 3; i++)
            PieceSelectionnee.SeFaireTourner();
        PieceA.Rotation += 90;
        _nbtour--;
    }

    // place la pièce

    /// <summary>
    /// Vérifie si la cellule cliquée peut permettre le placement d'une <see cref="Piece"/>.
    /// </summary>
    /// <param name="row">Ligne de la cellule.</param>
    /// <param name="col">Colonne de la cellule.</param>
    private void CelluleCliquee(int row, int col)
    {
        if (!PeutJouer()) return;

        var position = new Position(row, col);
        if (!PlacerPiece(position)) return;

        PasserAuJoueurSuivant();
    }

    /// <summary>
    /// Définit si un <see cref="Joueur"/> peut jouer ou non.
    /// </summary>
    /// <returns><c>true</c> si il peut, <c>false</c> sinon.</returns>
    private bool PeutJouer()
    {
        return PieceSelectionnee != null &&
               PieceSelectionnee.Couleur == JoueurManager.JoueurCourant.Couleur;
    }

    /// <summary>
    /// Place la <see cref="Piece"/> sélectionnée sur la <see cref="Position"/> donnée en paramètre.
    /// </summary>
    /// <param name="position"><see cref="Position"/> sur laquelle la <see cref="Piece"/> va être placée.</param>
    /// <returns><c>true</c> si le placement est posible, <c>false</c> sinon.</returns>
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
    
    /// <summary>
    /// Passe le tour au <see cref="Joueur"/> suivant.
    /// </summary>
    private void PasserAuJoueurSuivant()
    {
        PieceSelectionnee = null; 
        _etatOriginalPiece.Clear(); 
        PieceA.Source = null;      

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

    /// <summary>
    /// Change l'état de la couleur des boutons selon le tour du <see cref="Joueur"/>.
    /// </summary>
    private void ChangerJoueur()
    {
        ColoreToutInventaire(Colors.DarkSlateGray);
        JoueurManager.ChangerDeJoueur();
        ColoreToutInventaire(Colors.Transparent);
    }

    /// <summary>
    /// S'occupe de la gestion d'un tour d'un <see cref="Bot"/>.
    /// </summary>
    /// <param name="bot">Le <see cref="Bot"/> dont c'est le tour.</param>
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
            var piece=bot.JouerUnTour(plateau);
            ColorerBoutonPiece(piece, Colors.DarkGray, true);
        }

        TerminerPartie();
    }

    /// <summary>
    /// Envoie les informations à l'historique à la fin de la partie.
    /// </summary>
    public void TerminerPartie()
    {
        var appShell = (AppShell)Shell.Current;
        TimeGame = Duree + (DateTime.Now - startTime);
        gameHistory = new GameHistory(TimeGame, plateau, JoueurManager.Joueur1, JoueurManager.Joueur2,JoueurManager.JoueurCourant == JoueurManager.Joueur1 ? 0 : 1); 
        appShell.AjouterPartie(gameHistory);
        FinDePartie();
    }


    //navigation
    /// <summary>
    /// Envoie sur la page <see cref="Results"/>.
    /// </summary>
    private async void FinDePartie()
    {
        await Navigation.PushAsync(new Results(gameHistory));
    }

    /// <summary>
    /// Envoie sur la page <see cref="SettingsPage"/>.
    /// </summary>
    private async void OnClickedSetting(object? source, EventArgs args)
    {
        await Navigation.PushAsync(new SettingsPage(this));
    }
}