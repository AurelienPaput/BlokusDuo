static void Main(string[] args)
{
    Console.WriteLine("Hello world");
   /// AfficherMenuEntree();
}
/*
/// <summary>
/// Méthode qui permet à un joueur de placer une pièce sur le plateau de jeu.
/// </summary>
/// <param name="p">La pièce p que le joueur veut placer.</param>
/// 

public void AfficherPlateau()
        {
            Console.WriteLine("+---------------------------+");
            for (int ligne = 0; ligne < plateau.GetLength(0); ligne++)
            {
                Console.Write("|");
                for (int colonne = 0; colonne < plateau.GetLength(1); colonne++)
                {
                    if (plateau[ligne, colonne] == -1) Console.Write("o|");
                    if (plateau[ligne, colonne] == 0) Console.Write(" |");
                }
                Console.WriteLine();
                Console.WriteLine("+---------------------------+");
            }

        }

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