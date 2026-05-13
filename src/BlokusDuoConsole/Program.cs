using BlokusLibrary;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{
    static void Main(string[] args)
    {
        AfficherMenuEntree();
    }

    //Rotation des pièces
    void Tourner(Joueur j, Piece p)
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


    //affichage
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

    public static void AfficherPlateau(Plateau plateau)
    {
        Console.WriteLine("+---------------------------+");
        for (int ligne = 0; ligne < plateau.plateau.GetLength(0); ligne++)
        {
            Console.Write("|");
            for (int colonne = 0; colonne < plateau.plateau.GetLength(1); colonne++)
            {
                int val = plateau.plateau[ligne, colonne];

                if (val == 1)
                {
                    Console.BackgroundColor = ConsoleColor.DarkYellow; // orange approx
                    Console.Write("  ");
                    Console.ResetColor();
                    Console.Write("|");
                }
                else if (val == 2)
                {
                    Console.BackgroundColor = ConsoleColor.Magenta; // violet approx
                    Console.Write("  ");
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
                return true;  // on reprend la partie
            case "2":
                return false; // on quitte la partie
            default:
                Console.WriteLine("Choix invalide.");
                return AfficherMenuParametres();
        }
    }


                /*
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
                                joueurManager.JoueurCourant.OnPieceRotation += Tourner(joueurManager.JoueurCourant,pieceJouee);
                            case "2":
                                joueurManager.JoueurCourant.OnPieceRotation += Retourner(joueurManager.JoueurCourant, pieceJouee);
                            case "3":
                                Console.WriteLine("Choix invalide.");
                                return AfficherMenuParametres();
                        }
                    }
                    
                }
                */


    // Démarer une partie

    static void DemarrerPartie(bool contreBot)
    {
        Console.Clear();

        Console.Write("Entrez le pseudonyme du Joueur 1 : ");
        string pseudo1 = Console.ReadLine();
        Humain joueur1 = new Humain(pseudo1, 1);

        Joueur joueur2;
        if (contreBot)
        {
            joueur2 = new Bot(2);
            Console.WriteLine("Le Bot a été créé.");
        }
        else
        {
            Console.Write("Entrez le pseudonyme du Joueur 2 : ");
            string pseudo2 = Console.ReadLine();
            joueur2 = new Humain(pseudo2, 2);
        }

        Plateau plateau = new Plateau();
        JoueurManager joueurManager = new JoueurManager(joueur1, joueur2);

        LancerPartie(plateau, joueurManager);


        // boucle de jeu


        plateau.OnPlateauModifie += AfficherPlateau;
        LancerPartie(plateau, joueurManager);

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
                    joueurManager.JoueurCourant.JouerUnTour(plateau);//joue un tour
                    continue;
                }
                joueurManager.ChangerDeJoueur();
            }

            // résultat

            static void AfficherResultats(JoueurManager joueurManager)
            {
                joueurManager.Joueur1.AjouterBonus();
                joueurManager.Joueur2.AjouterBonus();

                string nomJ1 = joueurManager.Joueur1 is Humain h1 ? h1.Pseudonyme : "Bot";
                string nomJ2 = joueurManager.Joueur2 is Humain h2 ? h2.Pseudonyme : "Bot";

                Console.Clear();
                Console.WriteLine("=== RESULTATS ===");
                Console.WriteLine($"Joueur 1 - Score :{joueurManager.Joueur1.Score}");
                Console.WriteLine($"Joueur 2 - Score :{joueurManager.Joueur2.Score}");

                if (joueurManager.Joueur1.Score > joueurManager.Joueur2.Score)
                {
                    Console.WriteLine($"{joueurManager.Joueur1.Score} a gagné !");
                }
                else if (joueurManager.Joueur2.Score > joueurManager.Joueur1.Score)
                {
                    Console.WriteLine($"{joueurManager.Joueur2.Score}a gagné !");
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
    }
}