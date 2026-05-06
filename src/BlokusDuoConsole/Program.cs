using BlokusLibrary;

public class Program
{
    static void Main(string[] args)
    {
        AfficherMenuEntree();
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




    // Démarer une partie

    static void DemarrerPartie(bool contreBot)
    {
        Console.Clear();

        Console.Write("Entrez le pseudonyme du Joueur 1 : ");
        string? pseudo1 = Console.ReadLine();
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
            string? pseudo2 = Console.ReadLine();
            joueur2 = new Humain(pseudo2, 2);
        }

        Plateau plateau = new Plateau();
        JoueurManager joueurManager = new JoueurManager(joueur1, joueur2);

        LancerPartie(plateau, joueurManager);


        // boucle de jeu
        /*
 
        plateau.PlateauModifie += plateau.AfficherPlateau;
        LancerPartie(plateau, joueurManager);               //On abonnes l'affichage a cet événement avant d'appler LancerPartie.

        static void LancerPartie(Plateau plateau, JoueurManager joueurManager)
        {
            while (true)
            {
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

        */
            // résultat

        static void AfficherResultats(JoueurManager joueurManager)
        {
            Joueur j1 = joueurManager.JoueurCourant;
            Joueur j2 = joueurManager.Joueur2;

            j1.AjouterBonus();
            j2.AjouterBonus();

            string nomJ1 = j1 is Humain h1 ? h1.Pseudonyme : "Bot";
            string nomJ2 = j2 is Humain h2 ? h2.Pseudonyme : "Bot";

            Console.Clear();
            Console.WriteLine("=== RESULTATS ===");
            Console.WriteLine($"Joueur 1 - Score :{j1.Score}");
            Console.WriteLine($"Joueur 2 - Score :{j2.Score}");

            if (j1.Score > j2.Score)
            {
                Console.WriteLine($"{j1.Score} a gagné !");
            }
            else if (j2.Score > j1.Score)
            {
                Console.WriteLine($"{j2.Score}a gagné !");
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



//plus bon on doit faire jouer un tour
/*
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
*/
/// <summary>
/// Méthode qui permet à un joueur de faire tourner sa pièce en 2 dimension de 90°.
/// </summary>
/// <param name="p">La pièce p que le joueur veut tourner.</param>


//pareil
/*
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
/// 



void Retourner(Piece p)
{
    if (InventaireVide())
    {
        Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
    }

    Console.WriteLine("La pièce à été retrounée.");
}
*/
