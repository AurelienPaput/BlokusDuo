using BlokusLibrary;
using System;
using System.IO.Pipelines;

class Program
{
    static void Main(string[] args)
    {
        Joueur joueur5 = new Joueur(1);
        Joueur joueur6 = new Joueur(2);
        Plateau plateauRempliEntierement = new Plateau();

       
            AfficherPiece(joueur5   );
        
        //placement de toute les pieces du joueur 5
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[19], new Position(9, 8));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[13], new Position(7, 10));
        joueur5.Inventaire[17].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[17], new Position(5, 8));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[6], new Position(4, 12));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[20], new Position(2, 10));
        joueur5.Inventaire[12].SeFaireTourner();
        joueur5.Inventaire[12].SeFaireTourner();
        joueur5.Inventaire[12].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[12], new Position(1, 13));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[3], new Position(0, 8));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[7], new Position(1, 6));
        joueur5.Inventaire[10].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[10], new Position(3, 3));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[1], new Position(4, 6));
        joueur5.Inventaire[16].SeFaireTourner();
        joueur5.Inventaire[16].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[16], new Position(7, 4));
        joueur5.Inventaire[14].SeFaireTourner();
        joueur5.Inventaire[14].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[14], new Position(6, 2));
        joueur5.Inventaire[11].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[11], new Position(2, 0));
        joueur5.Inventaire[4].SeFaireTourner();
        joueur5.Inventaire[4].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[4], new Position(8, 0));
        joueur5.Inventaire[2].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[2], new Position(12, 1));
        joueur5.Inventaire[8].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[8], new Position(9, 3));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[18], new Position(12, 4));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[0], new Position(12, 6));
        joueur5.Inventaire[5].SeFaireTourner();
        joueur5.Inventaire[5].SeFaireTourner();
        joueur5.Inventaire[5].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[5], new Position(8, 13));
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[9], new Position(13, 9));
        joueur5.Inventaire[15].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur5.Inventaire[15], new Position(11, 11));
        
        //placement de toute les pieces du joueur 6
        joueur6.Inventaire[10].SeFaireTourner();
        joueur6.Inventaire[10].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[10], new Position(4, 3));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[1], new Position(3, 6));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[7], new Position(5, 6));
        joueur6.Inventaire[16].SeFaireTourner();
        joueur6.Inventaire[16].SeFaireTourner();
        joueur6.Inventaire[16].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[16], new Position(0, 4));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[17], new Position(2, 8));
        joueur6.Inventaire[13].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[13], new Position(13, 10));
        joueur6.Inventaire[6].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[6], new Position(3, 12));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[20], new Position(5, 10));
        joueur6.Inventaire[12].RetournerPiece();
        joueur6.Inventaire[12].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[12], new Position(6, 13));
        joueur6.Inventaire[3].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[3], new Position(7, 8));
        joueur6.Inventaire[15].SeFaireTourner();
        joueur6.Inventaire[15].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[15], new Position(8, 10));
        joueur6.Inventaire[11].SeFaireTourner();
        joueur6.Inventaire[11].SeFaireTourner();
        joueur6.Inventaire[11].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[11], new Position(1, 2));
        joueur6.Inventaire[14].RetournerPiece();
        joueur6.Inventaire[14].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[14], new Position(4, 0));
        joueur6.Inventaire[4].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[4], new Position(9, 1));
        joueur6.Inventaire[2].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[2], new Position(12, 0));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[8], new Position(12, 3));
        joueur6.Inventaire[18].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[18], new Position(9, 4));
        joueur6.Inventaire[19].RetournerPiece();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[19], new Position(10, 6));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[9], new Position(12, 9));
        joueur6.Inventaire[5].RetournerPiece();
        joueur6.Inventaire[5].SeFaireTourner();
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[5], new Position(13, 13));
        plateauRempliEntierement.RecevoirPiece(joueur6.Inventaire[0], new Position(13, 6));
        
        AfficherPlateau(plateauRempliEntierement);


    }
    public static void AfficherPiece(Joueur joueur)
    {

        for (int i = 0; i < joueur.Inventaire.Count; i++)
        {
            AfficherUnePiece(joueur.Inventaire[i], i);
        }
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
                    Console.BackgroundColor = ConsoleColor.DarkYellow; // orange approx
                    Console.Write(" ");
                    Console.ResetColor();
                    Console.Write("|");
                }
                else if (val == 2)
                {
                    Console.BackgroundColor = ConsoleColor.DarkMagenta; // violet approx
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

    public static void AfficherUnePiece(Piece piece, int numero)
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
        Console.WriteLine($"  [{numero + 1}]");
        Console.WriteLine();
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

}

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

    if (!inventaire.Contains<Piece>(p))
    {
        Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
    }

    Console.WriteLine("La pièce à été placée.");
}

/// <summary>
/// Méthode qui permet à un joueur de faire tourner sa pièce en 2 dimension de 90°.
/// </summary>
/// <param name="p">La pièce p que le joueur veut tourner.</param>
void Tourner(Piece p)
{
    if (InventaireVide())
    {
        Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
    }
       Console.WriteLine("La pièce à été tournée.");
}

/// <summary>
/// Méthode qui permet à un joueur de retourner sa pièce en 3 dimension de 180°. (Image mirroir de la pièce)
/// </summary>
/// <param name="p">La pièce p que le joueur veut retourner.</param>
void Retourner(Piece p)
{
    if (InventaireVide())
    {
        Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
    }

    Console.WriteLine("La pièce à été retrounée.");
}


using BlokusLibrary;

public class Program
{
    private static Plateau plateau;
    private static JoueurManager joueurManager;



    static void AfficherMenuEntree()
    {
        Console.Clear();
        Console.WriteLine("=== BLOKUS ===");
        Console.WriteLine("1. Nouvelle Partie");
        Console.WriteLine("2. Paramètres");
        Console.WriteLine("3. Quitter");
        Console.Write("Votre choix : ");

        string choix = Console.ReadLine();

        switch (choix)
        {
            case "1":
                AfficherMenuSelectionPartie();
                break;
            case"2":
                AfficherMenuParametres();
                break;
            case"3":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Choix Invalide.");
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
        Console.WriteLine("3.Retour");
        Console.WriteLine("Votre choix: ");

        string choix = Console.ReadLine();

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
            default :
                Console.WriteLine("Choix invalide.");
                AfficherMenuSelectionPartie();
                break;
        }
    }

    static void AfficherMenuParametres()
    {
        Console.Clear();
        Console.WriteLine("=== PARAMETRE ===");
        Console.WriteLine("1. Retour");
        Console.WriteLine("Votre choix : ");

        string choix = Console.ReadLine();

        if (choix == "1")
        {
            AfficherMenuEntree();
        }
        else
        {
            Console.WriteLine("Choix invalide.");
            AfficherMenuParametres();
        }
    }

    static void DemarrerPartie(bool contreBot)
    {
        Console.Clear ();
        Console.WriteLine("Entrez le nom du Joueur 1 : ");
        string nom1 = Console.ReadLine();

        Joueur joueur1 = new Humain(nom1, 1);
        Joueur joueur2;

        if (contreBot)
        {
            joueur2 = new Bot(2);
            Console.WriteLine("Le Bot a été créé.");
        }
        else
        {
            Console.WriteLine("Entrez le nom du Joueur 2 : ");
            string nom2 = Console.ReadLine();
            joueur2 = new Humain(nom2, 2);
        }

        plateau = new Plateau ();
        joueurManager = new JoueurManager (joueur1, joueur2);

        LancerPartie();
    }

    static void LancerPartie()
    {
        while (true)
        {
            plateau.AfficherPlateau();

            Joueur joueurActuel = joueurManager.JoueurCourant;

            if (joueurManager.EstBlocke(plateau))
            {
                Console.WriteLine($"{joueurActuel} ne peut plus jouer !");
                joueurManager.ChangerDeJoueur(joueurManager.Joueur2);

                if (joueurManager.EstBlocke(plateau){
                    Console.WriteLine("Les deux joueurs sont bloqués. Fin de la partie !");
                    AfficherResultats();
                    break;
                }
                continue;
            }
            Console.WriteLine($"\nC'est au tour de : {joueurActuel}");

            joueurActuel.Placer(null);

            joueurManager.ChangerDeJoueur(joueurManager.Joueur2);

        }
    }

    static void AfficherResultats()
    {
        Console.Clear();
        Console.WriteLine("=== RESULTATS ===");
        Console.WriteLine($"Joueur 1 - Score :{joueurManager.JoueurCourant.Score}");
        Console.WriteLine($"Joueur 2 - Score :{joueurManager.Joueur2.Score}");

        if(joueurManager.JoueurCourant.Score > joueurManager.Joueur2.Score)
        {
            Console.WriteLine($"{joueurManager.JoueurCourant} a gagné !");
        }
        else if(joueurManager.Joueur2.Score > joueurManager.JoueurCourant.Score)
        {
            Console.WriteLine($"{joueurManager.Joueur2}a gagné !");
        }
        else
        {
            Console.WriteLine("Egalité !");
        }

        Console.WriteLine("\nAppuyer sur une touche pour revenir au menu...");
        Console.ReadKey();
        AfficherMenuEntree();
    }
}
*/