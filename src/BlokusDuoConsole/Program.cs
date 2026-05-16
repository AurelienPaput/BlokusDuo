using System;
using System.Runtime.ExceptionServices;
using BlokusLibrary;
using Persistance;

namespace BlokusDuoConsole;
static class Program
{
    static readonly string VotreChoix = "Votre choix : ";
    static readonly string ChoixInvalide = "Choix invalide.";
    static readonly string Space = "                        ";
    static List<GameHistory> _historique = new();
    static DateTime DebutPartie;
    static DateTime FinPartie;

    static void Main(string[] args)
    {
        AfficherMenuEntree();
    }

    // =========================================================
    // MENUS
    // =========================================================

    static void AfficherMenuEntree()
    {
        Console.Clear();
        Console.WriteLine("=== BLOKUS ===");
        Console.WriteLine("1. Nouvelle Partie");
        Console.WriteLine("2. Règle");
        Console.WriteLine("3. Historique");
        Console.WriteLine("4. Quitter");
        Console.Write(VotreChoix);

        string? choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                AfficherMenuSelectionPartie();
                break;
            case "2":
                //règle
                break;
            case "3":
                AfficherHistorique();
                break;
            case "4":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine(ChoixInvalide);
                AfficherMenuEntree();
                break;
        }
    }

    static void AfficherMenuSelectionPartie()
    {
        Console.Clear();
        Console.WriteLine("=== SELECTION DE PARTIE ===");
        Console.WriteLine("1. Joueur vs Joueur");
        Console.WriteLine("2. Joueur vs Bot");
        Console.WriteLine("3. Retour");
        Console.Write(VotreChoix);

        string? choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                DemarrerPartie(false);
                break;
            case "2":
                DemarrerPartie(true);
                break;
            case "3":
                AfficherMenuEntree();
                break;
            default:
                Console.WriteLine(ChoixInvalide);
                AfficherMenuSelectionPartie();
                break;
        }
    }

    /// <summary>
    /// Menu paramètres accessible en cours de partie.
    /// Retourne true si le joueur veut continuer, false s'il veut quitter.
    /// </summary>
    static bool AfficherMenuParametres()
    {
        Console.Clear();
        Console.WriteLine("=== PARAMETRES ===");
        Console.WriteLine("1. Continuer la partie");
        Console.WriteLine("2. Quitter la partie");
        Console.Write(VotreChoix);

        string? choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                return true;
            case "2":
                return false;
            default:
                Console.WriteLine(ChoixInvalide);
                return AfficherMenuParametres();
        }
    }

    static bool AfficherMenuActions(Joueur joueur, Plateau plateau, Piece piece)
    {
        AfficherPlateau(plateau);
        AfficherUnePiece(piece);
        Console.WriteLine("=== ACTIONS ===");
        Console.WriteLine("1. Tourner");
        Console.WriteLine("2. Retourner");
        Console.WriteLine("3. Placer");
        Console.WriteLine("4. Retour");
        Console.Write(VotreChoix);

        string? choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                Tourner(joueur, piece);
                return AfficherMenuActions(joueur, plateau, piece);
            case "2":
                Retourner(joueur, piece);
                return AfficherMenuActions(joueur, plateau, piece);
            case "3":
                return AfficherMenuPlacement(joueur, plateau, piece);
            case "4":
                return false; 
            default:
                Console.WriteLine(ChoixInvalide);
                return AfficherMenuActions(joueur, plateau, piece);
        }
    }

    static bool AfficherMenuPlacement(Joueur joueur, Plateau plateau, Piece piece)
    {
        int newX;
        int newY;
        Console.Clear();
        AfficherPlateau(plateau);
        AfficherUnePiece(piece);
        Console.WriteLine("=== PLACEMENT DE LA PIECE ===");
        Console.WriteLine("Veuillez entrer les coordonnées. (retour : -1)");

        Console.WriteLine("Position X :");
        while (!int.TryParse(Console.ReadLine(), out newX))
            Console.Write("Valeur invalide pour X, recommencez : ");

        if (newX == -1)
            return AfficherMenuActions(joueur, plateau, piece);

        Console.WriteLine("Position Y :");
        while (!int.TryParse(Console.ReadLine(), out newY))
            Console.Write("Valeur invalide pour Y, recommencez : ");

        if (newY == -1)
            return AfficherMenuActions(joueur, plateau, piece);

        return Placer(joueur, piece, new Position(newX, newY), plateau);
    }


        static int AfficherMenuChoixPiece(Joueur j)
    {
        int idPiece;
        Console.WriteLine("=== CHOIX DE PIECE ===");
        Console.WriteLine("Vos pièces restantes : ");
        AfficherPiece(j);
        Console.WriteLine("Entrez l'ID de la pièce que vous voulez choisir.");
        Console.Write(VotreChoix);
        while (!int.TryParse(Console.ReadLine(), out idPiece) || idPiece > 21 || idPiece < 1)
        {
            Console.Write("Valeur invalide pour l'id de la pièce, recommencez : ");
        }

        return idPiece;
    }

    // =========================================================
    // DEMARRAGE 
    // =========================================================

    static void DemarrerPartie(bool contreBot)
    {
        Console.Clear();

        Console.Write("Entrez le pseudonyme du Joueur 1 : ");
        string? pseudo1 = Console.ReadLine();
        Humain joueur1 = string.IsNullOrWhiteSpace(pseudo1)
            ? new Humain(1)
            : new Humain(pseudo1, 1);

        Joueur joueur2;
        if (contreBot)
        {
            joueur2 = new Bot(2);
            Console.WriteLine("Le Bot a été créé.");
        }
        else
        {
            Console.Write("Entrez le pseudonyme du Joueur 2 : ");
            string? pseudo2 = Console.ReadLine();
            joueur2 = string.IsNullOrWhiteSpace(pseudo2)
                ? new Humain(2)
                : new Humain(pseudo2, 2);
        }

        Plateau plateau = new Plateau();
        JoueurManager joueurManager = new JoueurManager(joueur1, joueur2);

        plateau.OnPlateauModifie += AfficherPlateau;
        DebutPartie = DateTime.Now;
        LancerPartie(plateau, joueurManager);
    }

    // =========================================================
    // Boucle De Jeu
    // =========================================================

    static void LancerPartie(Plateau plateau, JoueurManager joueurManager)
    {
        bool finPartieBot = true;
        while (true)
        {
            if (joueurManager.EstBlocke(plateau))
            {
                Console.WriteLine($"{joueurManager.JoueurCourant} ne peut plus jouer !");
                joueurManager.ChangerDeJoueur();

                if (joueurManager.EstBlocke(plateau) || !finPartieBot)
                {
                    Console.WriteLine("Les deux joueurs sont bloqués. Fin de la partie !");
                    FinPartie = DateTime.Now;
                    TimeSpan duree = FinPartie - DebutPartie;
                    _historique.Add(new GameHistory(duree, plateau, joueurManager.Joueur1, joueurManager.Joueur2));
                    AfficherResultats(joueurManager);
                    break;
                }
                continue;
            }

            if (joueurManager.JoueurCourant is Humain humain)
            {
                Console.WriteLine($"\nC'est au tour de : {humain.Pseudonyme}");
                bool aPlace = GererTourHumain(humain, plateau);
                if (aPlace) joueurManager.ChangerDeJoueur();
            }
            else if (joueurManager.JoueurCourant is Bot bot)
            {
                Console.WriteLine($"\nC'est au tour de : Bot");
                finPartieBot = GererTourBot(bot, plateau, joueurManager);
            }
        }
    }

    static bool GererTourHumain(Humain humain, Plateau plateau)
    {
        AfficherPlateau(plateau);

        int choix = AfficherMenuTour();
        if (choix == 2)
        {
            bool quitter = AfficherMenuParametres();
            if (!quitter) Environment.Exit(0);
        }

        AfficherPlateau(plateau);
        int idPiece = AfficherMenuChoixPiece(humain);
        int posInv = humain.RechercherPiece(idPiece);

        while (posInv == -1)
        {
            Console.WriteLine("L'Id de la pièce est faux ou la pièce n'est pas/plus présente dans l'inventaire. Veuillez choisir une autre pièce.");
            AfficherPlateau(plateau);
            idPiece = AfficherMenuChoixPiece(humain);
            posInv = humain.RechercherPiece(idPiece);
        }

        return AfficherMenuActions(humain, plateau, humain.Inventaire[posInv]);
    }

    static bool GererTourBot(Bot bot, Plateau plateau, JoueurManager joueurManager)
    {
        bool finPartieBot = bot.JouerUnTour(plateau);
        joueurManager.ChangerDeJoueur();
        return finPartieBot;
    }

    // =========================================================
    // RESULTATS/HISTORIQUE
    // =========================================================

    static void AfficherResultats(JoueurManager joueurManager)
    {
        joueurManager.Joueur1.AjouterBonus();
        joueurManager.Joueur2.AjouterBonus();

        string nomJ1 = joueurManager.Joueur1 is Humain h1 ? h1.Pseudonyme : "Bot";
        string nomJ2 = joueurManager.Joueur2 is Humain h2 ? h2.Pseudonyme : "Bot";

        Console.Clear();
        Console.WriteLine("=== RESULTATS ===");
        Console.WriteLine($"{nomJ1} - Score : {joueurManager.Joueur1.Score}");
        Console.WriteLine($"{nomJ2} - Score : {joueurManager.Joueur2.Score}");

        if (joueurManager.Joueur1.Score > joueurManager.Joueur2.Score)
            Console.WriteLine($"{nomJ1} a gagné !");
        else if (joueurManager.Joueur2.Score > joueurManager.Joueur1.Score)
            Console.WriteLine($"{nomJ2} a gagné !");
        else
            Console.WriteLine("Egalité !");

        TimeSpan duree = FinPartie - DebutPartie;

        Console.Write($"La partie à duré {duree.Hours:D2}:{duree.Minutes:D2}:{duree.Seconds:D2}.");

        Console.WriteLine("\nAppuyer sur une touche pour revenir au menu...");
        Console.ReadKey();
        AfficherMenuEntree();
    }

    static void AfficherHistorique()
    {
        if (_historique.Count == 0)
        {
            ChargementStub stub = new ChargementStub();
            _historique = stub.ChargementGameHistory();
        }

        int index = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== HISTORIQUE ===");
            Console.WriteLine($"Partie {index + 1} / {_historique.Count}");
            Console.WriteLine("──────────────────────────────");

            GameHistory h = _historique[index];

            string nomJ1 = h.Joueur1 is Humain hum1 ? hum1.Pseudonyme : "Bot";
            string nomJ2 = h.Joueur2 is Humain hum2 ? hum2.Pseudonyme : "Bot";

            Console.WriteLine($"Durée    : {h.Duree.Hours:D2}:{h.Duree.Minutes:D2}:{h.Duree.Seconds:D2}");
            Console.WriteLine($"{nomJ1} - Score : {h.Joueur1.Score}");
            Console.WriteLine($"{nomJ2} - Score : {h.Joueur2.Score}");

            if (h.Joueur1.Score > h.Joueur2.Score)
                Console.WriteLine($"Gagnant : {nomJ1}");
            else if (h.Joueur2.Score > h.Joueur1.Score)
                Console.WriteLine($"Gagnant : {nomJ2}");
            else
                Console.WriteLine("Égalité !");

            Console.WriteLine("──────────────────────────────");
            Console.WriteLine("Plateau final :");
            Console.WriteLine();

            AfficherPlateau(h.plateau);

            Console.WriteLine();
            if (index > 0) Console.Write("<- | ");
            Console.Write("Q pour quitter");
            if (index < _historique.Count - 1) Console.Write(" | ->");
            Console.WriteLine();

            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    if (index > 0) index--;
                    break;
                case ConsoleKey.RightArrow:
                    if (index < _historique.Count - 1) index++;
                    break;
                case ConsoleKey.Q:
                    return;
            }
        }
    }

    // =========================================================
    // AFFICHAGE
    // =========================================================
    static int AfficherMenuTour()
    {
        string choix;
        do
        {
            Console.WriteLine("\n╔══════════════════════════╗");
            Console.WriteLine("║        VOTRE TOUR        ║");
            Console.WriteLine("╠══════════════════════════╣");
            Console.WriteLine("║  1. Choisir une pièce    ║");
            Console.WriteLine("║  2. Paramètres           ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.Write(VotreChoix);
            choix = Console.ReadLine();
        } while (choix != "1" && choix != "2");

        return int.Parse(choix);
    }

    public static void AfficherLogo()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("  ██████╗ ██╗      ██████╗ ██╗  ██╗██╗   ██╗███████╗");
        Console.WriteLine("  ██╔══██╗██║     ██╔═══██╗██║ ██╔╝██║   ██║██╔════╝");
        Console.WriteLine("  ██████╔╝██║     ██║   ██║█████╔╝ ██║   ██║███████╗");
        Console.WriteLine("  ██╔══██╗██║     ██║   ██║██╔═██╗ ██║   ██║╚════██║");
        Console.WriteLine("  ██████╔╝███████╗╚██████╔╝██║  ██╗╚██████╔╝███████║");
        Console.WriteLine("  ╚═════╝ ╚══════╝ ╚═════╝ ╚═╝  ╚═╝ ╚═════╝ ╚══════╝");
        Console.ResetColor();

        Console.Write(Space);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██████╗ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██╗   ██╗ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██████╗  ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write(Space);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██╔══██╗");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██║   ██║ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██╔═══██╗ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write(Space);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██║  ██║");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██║   ██║ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██║   ██║ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write(Space);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██║  ██║");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██║   ██║ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██║   ██║ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write(Space);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██████╔╝");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("╚██████╔╝ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("╚██████╔╝ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write(Space);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ╚═════╝ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" ╚═════╝  ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write(" ╚═════╝  ");
        Console.ResetColor();
        Console.WriteLine();

        Console.WriteLine();
    }

    public static void AfficherPlateau(Plateau plateau)
    {
        AfficherLogo();
        int nbColonnes = plateau.plateau.GetLength(0);
        int nbLignes = plateau.plateau.GetLength(1);

        int numWidth = Math.Max(nbLignes.ToString().Length, nbColonnes.ToString().Length);

        Console.Write(new string(' ', numWidth + 2));
        for (int colonne = 0; colonne < nbColonnes; colonne++)
            Console.Write(colonne.ToString().PadLeft(numWidth) + " ");
        Console.WriteLine();

        Console.Write(new string(' ', numWidth + 1) + "+");
        for (int colonne = 0; colonne < nbColonnes; colonne++)
            Console.Write(new string('-', numWidth) + "+");
        Console.WriteLine();

        for (int ligne = 0; ligne < nbLignes; ligne++)
        {
            Console.Write(ligne.ToString().PadLeft(numWidth) + " |");

            for (int colonne = 0; colonne < nbColonnes; colonne++)
            {
                int val = plateau.plateau[colonne, ligne];

                if (val == 1)
                {
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    Console.Write(new string(' ', numWidth));
                    Console.ResetColor();
                    Console.Write("|");
                }
                else if (val == 2)
                {
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    Console.Write(new string(' ', numWidth));
                    Console.ResetColor();
                    Console.Write("|");
                }
                else if (val == -1)
                {
                    Console.Write(new string(' ', numWidth - 1) + "o|");
                }
                else
                {
                    Console.Write(new string(' ', numWidth) + "|");
                }
            }
            Console.WriteLine();

            Console.Write(new string(' ', numWidth + 1) + "+");
            for (int colonne = 0; colonne < nbColonnes; colonne++)
                Console.Write(new string('-', numWidth) + "+");
            Console.WriteLine();
        }
    }
    public static void AfficherPiece(Joueur joueur)
    {
        for (int i = 0; i < joueur.Inventaire.Count; i++)
        {
            AfficherUnePiece(joueur.Inventaire[i]);
        }
    }

    public static void AfficherUnePiece(Piece piece)
    {
        var (minX, minY, maxX, maxY) = CalculerBornes(piece);

        int offsetX = -minX;
        int offsetY = -minY;
        int largeur = maxX - minX + 1;
        int hauteur = maxY - minY + 1;

        AfficherGrille(piece, offsetX, offsetY, largeur, hauteur);

        Console.WriteLine($"  [{piece.Id}]");
        Console.WriteLine();
    }

    private static (int minX, int minY, int maxX, int maxY) CalculerBornes(Piece piece)
    {
        int maxX = 0, maxY = 0, minX = 0, minY = 0;
        foreach (Position pos in piece.LesCellules)
        {
            if (pos.X > maxX) maxX = pos.X;
            if (pos.Y > maxY) maxY = pos.Y;
            if (pos.X < minX) minX = pos.X;
            if (pos.Y < minY) minY = pos.Y;
        }
        return (minX, minY, maxX, maxY);
    }

    private static void AfficherGrille(Piece piece, int offsetX, int offsetY, int largeur, int hauteur)
    {
        for (int y = 0; y < hauteur; y++)
        {
            for (int x = 0; x < largeur; x++)
            {
                bool cellule = EstUneCellule(piece, x, y, offsetX, offsetY);

                if (cellule)
                    AfficherCellule(piece, x, y, offsetX, offsetY);
                else
                    Console.Write("  ");
            }
            Console.WriteLine();
        }
    }

    private static bool EstUneCellule(Piece piece, int x, int y, int offsetX, int offsetY)
    {
        foreach (Position pos in piece.LesCellules)
            if (pos.X + offsetX == x && pos.Y + offsetY == y) return true;
        return false;
    }

    private static void AfficherCellule(Piece piece, int x, int y, int offsetX, int offsetY)
    {
        bool estOrigine = (x - offsetX) == 0 && (y - offsetY) == 0;
        Console.ForegroundColor = estOrigine
            ? ConsoleColor.White
            : (piece.Couleur == 1 ? ConsoleColor.DarkYellow : ConsoleColor.Magenta);
        Console.Write("■ ");
        Console.ResetColor();
    }

    // =========================================================
    // ACTIONS
    // =========================================================


    public static void Tourner(Joueur j, Piece p)
    {
        if (j.InventaireVide())
        {
            Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
            return;
        }

        if (!j.Inventaire.Contains<Piece>(p))
        {
            Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
            return;
        }
        p.SeFaireTourner();
        Console.WriteLine("La pièce à été tournée.");
    }

    public static void Retourner(Joueur j, Piece p)
    {
        if (j.InventaireVide())
        {
            Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
            return;
        }

        if (!j.Inventaire.Contains<Piece>(p))
        {
            Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
            return;
        }
        p.RetournerPiece();
        Console.WriteLine("La pièce à été retournée.");
    }

    public static bool Placer(Joueur j, Piece pi, Position pos, Plateau pla)
    {
        bool res = pla.RecevoirPiece(pi, pos);

        while (!res)
        {
            int newX;
            int newY;
            Console.WriteLine("La pièce n'a pas pu être placée car elle ne respecte pas une des règles du jeu. Veuillez redonner de nouvelles positions X et Y.");
            Console.Write("Position X :");
            while (!int.TryParse(Console.ReadLine(), out newX))
                Console.Write("Valeur invalide pour X, recommencez : ");

            if (newX == -1)
                return AfficherMenuActions(j, pla, pi);

            Console.Write("Position Y :");
            while (!int.TryParse(Console.ReadLine(), out newY))
                Console.Write("Valeur invalide pour Y, recommencez : ");

            if (newY == -1)
                return AfficherMenuActions(j, pla, pi);

            pos.SetNewPosition(newX, newY);
            res = pla.RecevoirPiece(pi, pos);
        }

        pla.PlacementPiece(pi, pos);
        Console.WriteLine("La pièce à été placée sur le plateau.");
        j.RetirerPiece(pi);
        return true;
    }
}
