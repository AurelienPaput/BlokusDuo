using BlokusLibrary;
using System;

class Program
{
    static void Main(string[] args)
    {
        // plateau avec toute les pièces posés
        Joueur joueur5 = new Humain(1);
        Joueur joueur6 = new Humain(2);
        Plateau plateauRempliEntierement = new Plateau();

        //placement de toute les pieces du joueur 5
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[19], new Position(9, 8));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[13], new Position(7, 10));
        joueur5.Inventaire[17].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[17], new Position(5, 8));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[6], new Position(4, 12));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[20], new Position(2, 10));
        joueur5.Inventaire[12].SeFaireTourner();
        joueur5.Inventaire[12].SeFaireTourner();
        joueur5.Inventaire[12].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[12], new Position(1, 13));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[3], new Position(0, 8));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[7], new Position(1, 6));
        joueur5.Inventaire[10].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[10], new Position(3, 3));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[1], new Position(4, 6));
        joueur5.Inventaire[16].SeFaireTourner();
        joueur5.Inventaire[16].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[16], new Position(7, 4));
        joueur5.Inventaire[14].SeFaireTourner();
        joueur5.Inventaire[14].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[14], new Position(6, 2));
        joueur5.Inventaire[11].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[11], new Position(2, 0));
        joueur5.Inventaire[4].SeFaireTourner();
        joueur5.Inventaire[4].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[4], new Position(8, 0));
        joueur5.Inventaire[2].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[2], new Position(12, 1));
        joueur5.Inventaire[8].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[8], new Position(9, 3));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[18], new Position(12, 4));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[0], new Position(12, 6));
        joueur5.Inventaire[5].SeFaireTourner();
        joueur5.Inventaire[5].SeFaireTourner();
        joueur5.Inventaire[5].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[5], new Position(8, 13));
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[9], new Position(13, 9));
        joueur5.Inventaire[15].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[15], new Position(11, 11));

        //placement de toute les pieces du joueur 6
        joueur6.Inventaire[10].SeFaireTourner();
        joueur6.Inventaire[10].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[10], new Position(4, 3));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[1], new Position(3, 6));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[7], new Position(5, 6));
        joueur6.Inventaire[16].SeFaireTourner();
        joueur6.Inventaire[16].SeFaireTourner();
        joueur6.Inventaire[16].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[16], new Position(0, 4));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[17], new Position(2, 8));
        joueur6.Inventaire[13].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[13], new Position(0, 10));
        joueur6.Inventaire[6].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[6], new Position(3, 12));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[20], new Position(5, 10));
        joueur6.Inventaire[12].RetournerPiece();
        joueur6.Inventaire[12].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[12], new Position(6, 13));
        joueur6.Inventaire[3].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[3], new Position(7, 8));
        joueur6.Inventaire[15].SeFaireTourner();
        joueur6.Inventaire[15].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[15], new Position(8, 10));
        joueur6.Inventaire[11].SeFaireTourner();
        joueur6.Inventaire[11].SeFaireTourner();
        joueur6.Inventaire[11].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[11], new Position(1, 2));
        joueur6.Inventaire[14].RetournerPiece();
        joueur6.Inventaire[14].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[14], new Position(4, 0));
        joueur6.Inventaire[4].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[4], new Position(9, 1));
        joueur6.Inventaire[2].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[2], new Position(12, 0));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[8], new Position(12, 3));
        joueur6.Inventaire[18].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[18], new Position(9, 4));
        joueur6.Inventaire[19].RetournerPiece();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[19], new Position(10, 6));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[9], new Position(12, 9));
        joueur6.Inventaire[5].RetournerPiece();
        joueur6.Inventaire[5].SeFaireTourner();
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[5], new Position(13, 13));
        plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[0], new Position(13, 6));


        AfficherPlateau(plateauRempliEntierement);
        //AfficherMenuEntree();
    }

    // =========================================================
    // MENUS
    // =========================================================

    static void AfficherMenuEntree()
    {
        Console.Clear();
        Console.WriteLine("=== BLOKUS ===");
        Console.WriteLine("1. Nouvelle Partie");
        Console.WriteLine("2. Quitter");
        Console.Write("Votre choix : ");

        string? choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                AfficherMenuSelectionPartie();
                break;
            case "2":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Choix invalide.");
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
        Console.Write("Votre choix : ");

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
                Console.WriteLine("Choix invalide.");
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
        Console.Write("Votre choix : ");

        string? choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                return true;
            case "2":
                return false;
            default:
                Console.WriteLine("Choix invalide.");
                return AfficherMenuParametres();
        }
    }

    // =========================================================
    // DEMARRAGE ET BOUCLE DE JEU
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
        LancerPartie(plateau, joueurManager);
    }


    static void LancerPartie(Plateau plateau, JoueurManager joueurManager)
    {
        while (true)
        {
            if (joueurManager.EstBlocke(plateau))
            {
                Console.WriteLine($"{joueurManager.JoueurCourant} ne peut plus jouer !");
                joueurManager.ChangerDeJoueur();

                if (joueurManager.EstBlocke(plateau))
                {
                    Console.WriteLine("Les deux joueurs sont bloqués. Fin de la partie !");
                    AfficherResultats(joueurManager);
                    break;
                }
                continue;
            }

            Console.WriteLine($"\nC'est au tour de : {joueurManager.JoueurCourant}");

            if (joueurManager.JoueurCourant is Bot)
            {
                joueurManager.JoueurCourant.JouerUnTour(plateau);
                continue;
            }

            joueurManager.ChangerDeJoueur();
        }
    }

    // =========================================================
    // RESULTATS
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

        Console.WriteLine("\nAppuyer sur une touche pour revenir au menu...");
        Console.ReadKey();
        AfficherMenuEntree();
    }

    // =========================================================
    // AFFICHAGE
    // =========================================================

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

        Console.Write("                        ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██████╗ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██╗   ██╗ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██████╗  ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("                        ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██╔══██╗");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██║   ██║ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██╔═══██╗ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("                        ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██║  ██║");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██║   ██║ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██║   ██║ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("                        ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██║  ██║");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("██║   ██║ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("██║   ██║ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("                        ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("  ██████╔╝");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("╚██████╔╝ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("╚██████╔╝ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("                        ");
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
        Console.WriteLine("+---------------------------+");
        for (int ligne = 0; ligne < plateau.plateau.GetLength(0); ligne++)
        {
            Console.Write("|");
            for (int colonne = 0; colonne < plateau.plateau.GetLength(1); colonne++)
            {
                int val = plateau.plateau[colonne, ligne];

                if (val == 1)
                {
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    Console.Write(" ");
                    Console.ResetColor();
                    Console.Write("|");
                }
                else if (val == 2)
                {
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    Console.Write(" ");
                    Console.ResetColor();
                    Console.Write("|");
                }
                else if (val == -1)
                {
                    Console.Write("o|");
                }
                else
                {
                    Console.Write(" |");
                }
            }
            Console.WriteLine();
            Console.WriteLine("+---------------------------+");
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
        int maxX = 0, maxY = 0, minX = 0, minY = 0;
        foreach (Position pos in piece.LesCellules)
        {
            if (pos.X > maxX) maxX = pos.X;
            if (pos.Y > maxY) maxY = pos.Y;
            if (pos.X < minX) minX = pos.X;
            if (pos.Y < minY) minY = pos.Y;
        }

        int offsetX = -minX;
        int offsetY = -minY;
        int largeur = maxX - minX + 1;
        int hauteur = maxY - minY + 1;

        for (int y = 0; y < hauteur; y++)
        {
            for (int x = 0; x < largeur; x++)
            {
                bool cellule = false;
                foreach (Position pos in piece.LesCellules)
                    if (pos.X + offsetX == x && pos.Y + offsetY == y) { cellule = true; break; }

                if (cellule)
                {
                    bool estOrigine = (x - offsetX) == 0 && (y - offsetY) == 0;
                    Console.ForegroundColor = estOrigine
                        ? ConsoleColor.White
                        : (piece.Couleur == 1 ? ConsoleColor.DarkYellow : ConsoleColor.Magenta);
                    Console.Write("■ ");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine($"  [{piece.Id}]");
        Console.WriteLine();
    }

    // =========================================================
    // CODE COMMENTE (à implémenter)
    // =========================================================

    /*
    /// <summary>
    /// Méthode qui permet à un joueur de placer une pièce sur le plateau de jeu.
    /// </summary>
    /// <param name="p">La pièce p que le joueur veut placer.</param>
    void Placer(Piece p)
    {
        if (InventaireVide())
        {
            Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
        }

        if (!j.Inventaire.Contains<Piece>(p))
        {
            Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
            return;
        }
        p.SeFaireTourner();
        Console.WriteLine("La pièce à été tournée.");
    }

    void Retourner(Joueur j, Piece p)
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

    Piece? Placer(Joueur j, Piece pi, Position pos, Plateau pla)
    {
        if (j.InventaireVide())
        {
            Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
            return null;
        }

        if (!j.Inventaire.Contains<Piece>(pi))
        {
            Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
            return null;
        }

        bool res = false;

        while (!res)
        {
            int newX;
            int newY;
            res = pla.RecevoirPiece(pi, pos);
            Console.WriteLine("La pièce n'a pas pu être placée car elle ne respecte pas une des règles du jeu. Veuillez redonner de nouvelles positions X et Y.");
            Console.WriteLine("Position X :");
            while (!int.TryParse(Console.ReadLine(), out newX))
            {
                Console.Write("Valeur invalide pour X, recommencez : ");
            }
            Console.WriteLine("Position Y :");
            while (!int.TryParse(Console.ReadLine(), out newY))
            {
                Console.Write("Valeur invalide pour Y, recommencez : ");
            }
            pos.SetNewPosition(newX, newY);
        }

        pla.PlacementPiece(pi, pos);
        Console.WriteLine("La pièce à été placée sur le plateau.");
        return pi;
    }

    // Tour du joueur humain (à implémenter dans LancerPartie)
    if (joueurManager.JoueurCourant is Humain)
    {
        int idPiece;
        Console.WriteLine("=== CHOIX DE PIECE ===");
        Console.WriteLine("Entrez l'ID de la pièce que vous voulez choisir.");
        Console.Write("Votre choix : ");
        while (!int.TryParse(Console.ReadLine(), out idPiece) || idPiece > 21 || idPiece < 1)
        {
            Console.Write("Valeur invalide pour l'id de la pièce, recommencez : ");
        }

        bool placed = false;
        while (!placed)
        {
            Console.WriteLine("=== CHOIX D'ACTION ===");
            Console.WriteLine("1. Tourner");
            Console.WriteLine("2. Retourner");
            Console.WriteLine("3. Placer");
            Console.Write("Votre choix : ");

            string? choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    joueurManager.JoueurCourant.OnPieceRotation += Tourner(joueurManager.JoueurCourant, pieceJouee);
                    break;
                case "2":
                    joueurManager.JoueurCourant.OnPieceRotation += Retourner(joueurManager.JoueurCourant, pieceJouee);
                    break;
                case "3":
                    // Placer la pièce
                    break;
                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }
    }
    */
}