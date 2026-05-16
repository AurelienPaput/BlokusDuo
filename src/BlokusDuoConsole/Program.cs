using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using BlokusLibrary;
using Persistance;
using System.Text;

namespace BlokusDuoConsole;
static class Program
{
    /// <summary>
    /// Variable pour afficher "Votre Choix :".
    /// </summary>
    static readonly string VotreChoix = "Votre choix : ";

    /// <summary>
    /// Variable pour afficher "Choix invalide".
    /// </summary>
    static readonly string ChoixInvalide = "Choix invalide.";

    /// <summary>
    /// Variable pour Variable pour afficher une suite d'espaces pour l'affichage de logos.
    /// </summary>
    static readonly string Space = "                        ";
    static List<GameHistory> _historique = new();

    /// <summary>
    /// Variable qui retient l'heure de départ de la partie.
    /// </summary>
    static DateTime DebutPartie;

    /// <summary>
    /// Variable qui retient l'heure de fin de la partie.
    /// </summary>
    static DateTime FinPartie;

    static void Main(string[] args)
    {
        AfficherMenuEntree();
    }

    // =========================================================
    // MENUS
    // =========================================================

    /// <summary>
    /// Affichage du Menu d'entrée dans l'application console.
    /// </summary>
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
                ReglesDuJeu();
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

    /// <summary>
    /// Affichage du Menu pour selectioner le mode de jeu.
    /// </summary>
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
    /// Menu paramètres accessible en cours de partie pour choisir si on veut continuer ou arrêter la partie en cours.
    /// </summary>
    /// <returns> <c>true</c> si le joueur veut continuer, <c>false</c> s'il veut quitter.</returns>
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

    /// <summary>
    /// Affichage du menu d'actions faisables par le Joueur.
    /// </summary>
    /// <param name="joueur">Le <see cref="Joueur"/> qui fait actuellement ses actions.</param>
    /// <param name="plateau">Le <see cref="Plateau"/> sur lequel les actions du joueur vont faire effet.</param>
    /// <param name="piece">La <see cref="Piece"/> choisie par le joueur pour son tour.</param>
    /// <returns>Le code retour de <see cref="AfficherMenuPlacement"/>. si on choisi de placer la pièce, <c>false</c> si on décide de retourner en arrière.</returns>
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

    /// <summary>
    /// Affichage du menu permettant au Joueur de choisir où placer la pièce qu'il à choisi.
    /// </summary>
    /// <param name="joueur">Le <see cref="Joueur"/> qui fait actuellement ses actions.</param>
    /// <param name="plateau">Le <see cref="Plateau"/> sur lequel les actions du joueur vont faire effet.</param>
    /// <param name="piece">La <see cref="Piece"/> choisie par le joueur pour son tour.</param>
    /// <returns>Le code retour de <see cref="Placer"/>.</returns>
    static bool AfficherMenuPlacement(Joueur joueur, Plateau plateau, Piece piece)
    {
        int newX; //Position X qui sera utilisée pour la pièce.
        int newY; //Position Y qui sera utilisée pour la pièce.
        Console.Clear();
        AfficherPlateau(plateau);
        AfficherUnePiece(piece);

        Console.WriteLine("=== RAPPEL ===");
        Console.WriteLine("Les pièces possède un carré blanc, qui représente la position\n" +
                          "(0,0) de la pièce. Quand le jeu vous demande ou placer la pièce,\n" +
                          "la position demandée est celle du point blanc.\n");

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

    /// <summary>
    /// Affichage du menu pour le choix d'une pièce par un joueur.
    /// </summary>
    /// <param name="joueur">Le <see cref="Joueur"/> qui fait actuellement ses actions.</param>
    /// <returns>Le <see cref="Piece.Id"/> de la pièce qui à été choisie par le joueur.</returns>
    static int AfficherMenuChoixPiece(Joueur joueur)
    {
        int idPiece;
        Console.WriteLine("=== CHOIX DE PIECE ===");
        Console.WriteLine("Vos pièces restantes : ");
        AfficherPiece(joueur);
        Console.WriteLine("Entrez l'ID de la pièce que vous voulez choisir.");
        Console.Write(VotreChoix);
        while (!int.TryParse(Console.ReadLine(), out idPiece) || idPiece > 21 || idPiece < 1)
        {
            Console.Write("Valeur invalide pour l'id de la pièce, recommencez : ");
        }

        return idPiece;
    }

    /// <summary>
    /// Affichage des règles du jeu BlokusDUO.
    /// </summary>
    static void ReglesDuJeu()
    {
        Console.Clear();
        Console.WriteLine("=== REGLES DU JEU ===");
        Console.WriteLine("\n=== MATÉRIEL ===\n\n" +
                          "-1 Plateau de jeu de 196 cases (14x14) \n" +
                          "-42 pièces (21 pièces Oranges | 21 pièces Violettes)\n" +
                          "Les pièces possède un carré blanc, qui représente la position\n" +
                          "(0,0) de la pièce. Quand le jeu vous demande ou placer la pièce,\n" +
                          "la position demandée est celle du point blanc.");
        Console.WriteLine("\n=== BUT DU JEU ===\n\nPour chaque joueur, l’objectif est de placer le maximum de carrés sur le plateau.");
        Console.WriteLine("\n=== DÉROULEMENT D'UNE PARTIE ===\n");
        Console.WriteLine("Chaque joueur possède 21 pièces d’une même couleur. Le joueur 1 est orange\n" +
                          "tandis que le deuxième est violet. Le premier joueur place la première pièce\n" +
                          "de son choix sur le plateau de telle sorte que celle-ci recouvre l’un des points\n" +
                          "de départ du plateau.\n");
        Console.WriteLine("Pour les tours suivants, chaque nouvelle pièce posée doit toucher une pièce de\n" +
                          "la même couleur par un ou plusieurs coins et jamais par les cotés. Cependant,\n" +
                          "les pièces de couleur différente peuvent se toucher par les cotés\n");
        Console.WriteLine("Les pièces du jeu peuvent être disposées dans n’importe quel sens sur le\n" +
                          "plateau. Une pièce posée sur le plateau ne peut plus être déplacée jusqu’à la\n" +
                          "fin de la partie.");
        Console.WriteLine("\n=== FIN DE LA PARTIE ===\n");
        Console.WriteLine("Lorsqu’un joueur ne peut plus placer de pièce, il laisse l’autre joueur jouer,\njusqu’au moment où ce dernier est bloqué à son tour.\n" +
                          "Lorsque les deux joueurs sont bloqués, chacun compte le nombre de carrés qu’il n’a\n" +
                          "pu placer sur le plateau et calcule son résultat:\n" +
                          "-1 point par carré non posé.\n" +
                          "+15 points si les 21 pièces ont été posées \n" +
                          "+20 points si les 21 pièces ont été posées avec le carré solitaire en dernière position.");

        Console.WriteLine("\n\nAppuyer sur une touche pour revenir au menu...");
        Console.ReadKey();
        AfficherMenuEntree();

    }

    // =========================================================
    // DEMARRAGE 
    // =========================================================

    /// <summary>
    /// Méthode pour définir les variables de bases qui serviront à lancer une partie.
    /// </summary>
    /// <param name="contreBot"><c>true</c> si la partie se fait contre un <see cref="Bot"/>, false si elle se fait contre un <see cref="Joueur"/>. </param>
    static void DemarrerPartie(bool contreBot)
    {
        Console.Clear();

        Console.Write("Entrez le pseudonyme du Joueur 1 : ");
        string? pseudo1 = Console.ReadLine();
        Humain joueur1 = string.IsNullOrWhiteSpace(pseudo1)
            ? new Humain(1) //Création d'un Humain sans Pseudo ("John Doe").
            : new Humain(pseudo1, 1); //Création d'un humain avec le pseudo donné.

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

        Plateau plateau = new Plateau(); //Création du plateau sur lequel sera joué la partie.
        JoueurManager joueurManager = new JoueurManager(joueur1, joueur2); //Création du gérant de la partie (Définit qui est le joueur courant, permet l'accès aux variables des joueurs, etc).

        plateau.OnPlateauModifie += AfficherPlateau;
        DebutPartie = DateTime.Now; //Prend l'heure de départ de la partie.
        LancerPartie(plateau, joueurManager);
    }

    // =========================================================
    // Boucle De Jeu
    // =========================================================

    /// <summary>
    /// Boucle qui permet au jeu d'être joué.
    /// </summary>
    /// <param name="plateau"> Le <see cref="Plateau"/> sur lequel sera joué la partie.</param>
    /// <param name="joueurManager"> Le gestionaire des <see cref="Joueur"/> pour la partie.</param>
    static void LancerPartie(Plateau plateau, JoueurManager joueurManager)
    {
        bool finPartieBot = true; //Variable pour savoir si le Bot n'arrive plus à jouer.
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
                bool aPlace = GererTourHumain(humain, plateau); //Booléen pour savoir si le joueur à placé sa pièce, afin de tester si on peut passer au joueur suivant.
                if (aPlace) joueurManager.ChangerDeJoueur();
            }
            else if (joueurManager.JoueurCourant is Bot bot)
            {
                Console.WriteLine($"\nC'est au tour de : Bot");
                finPartieBot = GererTourBot(bot, plateau, joueurManager);
            }
        }
    }

    /// <summary>
    /// Méthode qui s'occupe de la gestion du tour d'un <see cref="Humain"/>.
    /// </summary>
    /// <param name="humain">L'<see cref="Humain"/> dont c'est le tour</param>
    /// <param name="plateau">le <see cref="Plateau"/> sur lequel la partie à lieu.</param>
    /// <returns>Le code de retour de <see cref="AfficherMenuActions(Joueur, Plateau, Piece)"/>.</returns>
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
        int idPiece = AfficherMenuChoixPiece(humain); //Id de la pièce que le Joueur Humain veut utiliser.
        int posInv = humain.RechercherPiece(idPiece); //Position dans l'inventaire du Joueur de la pièce

        while (posInv == -1)
        {
            Console.WriteLine("L'Id de la pièce est faux ou la pièce n'est pas/plus présente dans l'inventaire. Veuillez choisir une autre pièce.");
            AfficherPlateau(plateau);
            idPiece = AfficherMenuChoixPiece(humain);
            posInv = humain.RechercherPiece(idPiece);
        }

        return AfficherMenuActions(humain, plateau, humain.Inventaire[posInv]);
    }

    /// <summary>
    /// Méthode qui s'occupe de la gestion du tour d'un <see cref="Bot"/>
    /// </summary>
    /// <param name="bot">Le <see cref="Bot"/> dont c'est le tour.</param>
    /// <param name="plateau">Le <see cref="Plateau"/> sur lequel la partie à lieu.</param>
    /// <param name="joueurManager">Le gestionaire de <see cref="Joueur"/> qui sert à changer le joueur dont c'est le tour.</param>
    /// <returns><c>true</c> si le bot est bloqué, <c>false</c> sinon</returns>
    static bool GererTourBot(Bot bot, Plateau plateau, JoueurManager joueurManager)
    {
        bool finPartieBot = bot.JouerUnTour(plateau);
        joueurManager.ChangerDeJoueur();
        return finPartieBot;
    }

    // =========================================================
    // RESULTATS/HISTORIQUE
    // =========================================================

    /// <summary>
    /// Affichage des résultats de la fin de la partie.
    /// </summary>
    /// <param name="joueurManager">Le <see cref="JoueurManager"/> qui s'occupait de la gestion des <see cref="Joueur"/> en partie.</param>
    static void AfficherResultats(JoueurManager joueurManager)
    {
        FinPartie = DateTime.Now; //Prend l'heure de fin de la partie.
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

        TimeSpan duree = FinPartie - DebutPartie; //Calcul de la durée totale de la partie.

        Console.Write($"La partie à duré {duree.Hours:D2}:{duree.Minutes:D2}:{duree.Seconds:D2}.");

        Console.WriteLine("\nAppuyer sur une touche pour revenir au menu...");
        Console.ReadKey();
        AfficherMenuEntree();
    }

    /// <summary>
    /// Méthode pour Afficher l'Historique de parties enregistrées.
    /// </summary>
    static void AfficherHistorique()
    {
        ChargerHistorique();

        int index = 0;

        while (true)
        {
            AfficherPartie(index);

            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Q)
                return;

            index = ChangerIndex(index, key);
        }
    }

    /// <summary>
    /// Méthode pour charger l'historique de parties enregistrées dans le Stub.
    /// </summary>
    static void ChargerHistorique()
    {
        if (_historique.Count == 0)
        {
            ChargementStub stub = new ChargementStub();
            _historique = stub.ChargementGameHistory();
        }
    }      
    

    /// <summary>
    /// Méthode utilisée par l'affichage d'historique pour afficher une partie.
    /// </summary>
    /// <param name="index">Index de la partie dans l'historique de parties.</param>
    static void AfficherPartie(int index)
    {
        Console.Clear();

        GameHistory h = _historique[index];

        string nomJ1 = ObtenirNomJoueur(h.Joueur1);
        string nomJ2 = ObtenirNomJoueur(h.Joueur2);

        Console.WriteLine("=== HISTORIQUE ===");
        Console.WriteLine($"Partie {index + 1} / {_historique.Count}");
        Console.WriteLine("──────────────────────────────");

        Console.WriteLine($"Durée : {h.Duree:hh\\:mm\\:ss}");
        Console.WriteLine($"{nomJ1} - Score : {h.Joueur1.Score}");
        Console.WriteLine($"{nomJ2} - Score : {h.Joueur2.Score}");

        Console.WriteLine($"Gagnant : {DeterminerGagnant(h, nomJ1, nomJ2)}");

        Console.WriteLine("──────────────────────────────");
        Console.WriteLine("Plateau final :");
        Console.WriteLine();

        AfficherPlateau(h.plateau);

        Console.WriteLine();
        AfficherNavigation(index);
    }

    /// <summary>
    /// Méthode pour obtenir le nom du joueur pour l'affichage de l'historique.
    /// </summary>
    /// <param name="joueur">Joueur dont on veut obtenir le nom.</param>
    /// <returns>Le <c>nom</c> du joueur qu'on cherchais à obtenir.</returns>
    static string ObtenirNomJoueur(Joueur joueur)
    {
        return joueur is Humain humain
            ? humain.Pseudonyme
            : "Bot";
    }

    /// <summary>
    /// Méthode qui determine le gagnant de la partie pour l'affichage de l'historique de parties.
    /// </summary>
    /// <param name="h">Historique des parties.</param>
    /// <param name="nomJ1">Nom du premier <see cref="Joueur"/>.</param>
    /// <param name="nomJ2">Nom du deuxième <see cref="Joueur"/>.</param>
    /// <returns>Le <c>nom du joueur 1</c> si c'est lui le gagnant, du <c>joueur 2</c> si c'est lui le gagnant, <c>Égalité</c> sinon.</returns>
    static string DeterminerGagnant(GameHistory h, string nomJ1, string nomJ2)
    {
        if (h.Joueur1.Score > h.Joueur2.Score)
            return nomJ1;

        if (h.Joueur2.Score > h.Joueur1.Score)
            return nomJ2;

        return "Égalité";
    }

    /// <summary>
    /// Affichage de la navigation dans l'historique de parties.
    /// </summary>
    /// <param name="index">Index de la partie actuellement visible.</param>
    static void AfficherNavigation(int index)
    {
        if (index > 0)
            Console.Write("<- | ");

        Console.Write("Q pour quitter");

        if (index < _historique.Count - 1)
            Console.Write(" | ->");

        Console.WriteLine();
    }

    /// <summary>
    /// Méthode pour changer l'index de la partie que l'on observe actuellement sur l'historique.
    /// </summary>
    /// <param name="index">Index de la partie acutellement visible.</param>
    /// <param name="key">la dernière touche préssée par le Joueur sur son Clavier.</param>
    /// <returns>Le nouvel indexe de la partie à prendre dans l'historique.</returns>
    static int ChangerIndex(int index, ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.LeftArrow:
                return index > 0 ? index - 1 : index;

            case ConsoleKey.RightArrow:
                return index < _historique.Count - 1 ? index + 1 : index;

            default:
                return index;
        }
    }
    // =========================================================
    // AFFICHAGE
    // =========================================================

    /// <summary>
    /// Affichage du menu de selection de choix du Joueur Courant.
    /// </summary>
    /// <returns><c>1</c> si le joueur choisi de placer une <see cref="Piece"/>, <c>2</c> si le joueur veut accéder aux paramètres en pleine partie.</returns>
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
            choix = Console.ReadLine() ?? string.Empty;
        } while (choix != "1" && choix != "2");

        return int.Parse(choix);
    }

    /// <summary>
    /// Affichage du Logo du Jeu en Console.
    /// </summary>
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

    /// <summary>
    /// Affichage du plateau de jeu en Console.
    /// </summary>
    /// <param name="plateau"></param>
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

    /// <summary>
    /// Affichage en console de toutes les <see cref="Piece"/> d'un <see cref="Joueur"/>.
    /// </summary>
    /// <param name="joueur">Le <see cref="Joueur"/> dont on affiche les <see cref="Piece"/>.</param>
    public static void AfficherPiece(Joueur joueur)
    {
        for (int i = 0; i < joueur.Inventaire.Count; i++)
        {
            AfficherUnePiece(joueur.Inventaire[i]);
        }
    }

    /// <summary>
    /// Affichage d'une seule pièce.
    /// </summary>
    /// <param name="piece"><see cref="Piece"/> que l'on veut afficher.</param>
    public static void AfficherUnePiece(Piece piece)
    {
        var (minX, minY, maxX, maxY) = CalculerBornes(piece); //valeures minimales et maximales des positions des cellules d'une pièce.

        int offsetX = -minX; //Calcul du décalage de X pour les valeurs négatives.
        int offsetY = -minY; //Calcul du décalage de Y pour les valeurs négatives.

        //Grille sur laquelle sera affichée la pièce en console.
        int largeur = maxX - minX + 1;
        int hauteur = maxY - minY + 1;

        AfficherGrille(piece, offsetX, offsetY, largeur, hauteur);

        Console.WriteLine($"  [{piece.Id}]");
        Console.WriteLine();
    }

    /// <summary>
    /// Calcule les positions minimales et maximales des X et Y d'une pièce pour l'affichage.
    /// </summary>
    /// <param name="piece"><see cref="Piece"/> dont on cherche les valeurs min et max de X et Y.</param>
    /// <returns>positions minimales et maximales des X et Y d'une pièce</returns>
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

    /// <summary>
    /// Affichage des cellules d'une pièce selon sur un espace de la console dédié.
    /// </summary>
    /// <param name="piece"><see cref="Piece"/> à afficher.</param>
    /// <param name="offsetX">Décalage X pour les positions négatives.</param>
    /// <param name="offsetY">Décalage Y pour les positions négatives.</param>
    /// <param name="largeur">Largeur de la grille d'affichage.</param>
    /// <param name="hauteur">hauteur de la grille d'affichage.</param>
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

    /// <summary>
    /// Permet de définir si on affiche une cellule ou un vide sur la console.
    /// </summary>
    /// <param name="piece"><see cref="Piece"/> que l'on cherche à afficher.</param>
    /// <param name="x">Position X de la cellule.</param>
    /// <param name="y">Position Y de la cellule.</param>
    /// <param name="offsetX">Décalage de X pour les valeurs négatives.</param>
    /// <param name="offsetY">Décalage de Y pour les valeurs négatives.</param>
    /// <returns><c>true</c> si la cellule est bien présente dans la pièce, <c>false</c> sinon.</returns>
    private static bool EstUneCellule(Piece piece, int x, int y, int offsetX, int offsetY)
    {
        foreach (Position pos in piece.LesCellules)
            if (pos.X + offsetX == x && pos.Y + offsetY == y) return true;
        return false;
    }

    /// <summary>
    /// Affichage en console de la cellule d'une pièce dans une couleure précise (Orange pour le joueur Orange, Magenta pour le joueur Violet, et Blanc pour le point (0,0) de la pièce.
    /// </summary>
    /// <param name="piece"><see cref="Piece"/> qu'on cherche à afficher.</param>
    /// <param name="x">Position X de la cellule qu'on veut afficher.</param>
    /// <param name="y">Position Y de la cellule qu'on veut afficher.</param>
    /// <param name="offsetX">Décalage de X pour les valeurs négatives.</param>
    /// <param name="offsetY">Décalage de Y pour les valeurs négatives.</param>
    private static void AfficherCellule(Piece piece, int x, int y, int offsetX, int offsetY)
    {
        bool estOrigine = (x - offsetX) == 0 && (y - offsetY) == 0;
        ConsoleColor couleurPiece = piece.Couleur == 1
            ? ConsoleColor.DarkYellow
            : ConsoleColor.Magenta;

        Console.ForegroundColor = estOrigine
            ? ConsoleColor.White
            : couleurPiece;
        Console.Write("■ ");
        Console.ResetColor();
    }

    // =========================================================
    // ACTIONS
    // =========================================================

    /// <summary>
    /// Méthode pour gérer l'action de tourner une pièce pour le Joueur actuel.
    /// </summary>
    /// <param name="joueur"><see cref="Joueur"/> qui essaye de tourner la pièce.</param>
    /// <param name="piece"><see cref="Piece"/> que le joueur tente de tourner.</param>
    public static void Tourner(Joueur joueur, Piece piece)
    {
        if (joueur.InventaireVide())
        {
            Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
            return;
        }

        if (!joueur.Inventaire.Contains<Piece>(piece))
        {
            Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
            return;
        }
        piece.SeFaireTourner();
        Console.WriteLine("La pièce à été tournée.");
    }

    /// <summary>
    /// Méthode pour gérer l'action de retourner une pièce pour le Joueur acutel. (Retourner consiste à se retrouver avec le mirroir de la pièce)
    /// </summary>
    /// <param name="joueur"><see cref="Joueur"/> qui essaye de retourner la pièce.</param>
    /// <param name="piece"><see cref="Piece"/> que le joueur tente de retourner</param>
    public static void Retourner(Joueur joueur, Piece piece)
    {
        if (joueur.InventaireVide())
        {
            Console.WriteLine("Plus de pièces disponibles : l'inventaire est vide.");
            return;
        }

        if (!joueur.Inventaire.Contains<Piece>(piece))
        {
            Console.WriteLine("La pièce à déjà été placée lors d'un tour précédent.");
            return;
        }
        piece.RetournerPiece();
        Console.WriteLine("La pièce à été retournée.");
    }

    /// <summary>
    /// Méthode pour gérer l'action de Placement d'un pièce sur le Plateau de jeu par le Joueur actuel.
    /// </summary>
    /// <param name="joueur"><see cref="Joueur"/> qui essaye de placer une pièce.</param>
    /// <param name="piece"><see cref="Piece"/> qui tente d'être placée par le joueur.</param>
    /// <param name="position"><see cref="Position"/> donnée à l'origine par le joueur courant pour le placement de la pièce.</param>
    /// <param name="plateau"><see cref="Plateau"/>sur lequel va être placé la pièce.</param>
    /// <returns><c>true</c> si la pièce à bien été placée, le code de retour de <see cref="AfficherMenuActions"/> si <c>-1</c> est donné pour retourner en arrière.</returns>
    public static bool Placer(Joueur joueur, Piece piece, Position position, Plateau plateau)
    {
        bool res = plateau.RecevoirPiece(piece, position); //True si la placement de base de la pièce est bon, false si le joueur doit donner des positions valides.

        while (!res)
        {
            int newX; //Nouvelle position X demandée au joueur.
            int newY; //Nouvelle position Y demandée au joueur.
            Console.WriteLine("La pièce n'a pas pu être placée car elle ne respecte pas une des règles du jeu. Veuillez redonner de nouvelles positions X et Y.");
            Console.Write("Position X :");
            while (!int.TryParse(Console.ReadLine(), out newX))
                Console.Write("Valeur invalide pour X, recommencez : ");

            if (newX == -1)
                return AfficherMenuActions(joueur, plateau, piece);

            Console.Write("Position Y :");
            while (!int.TryParse(Console.ReadLine(), out newY))
                Console.Write("Valeur invalide pour Y, recommencez : ");

            if (newY == -1)
                return AfficherMenuActions(joueur, plateau, piece);

            position.SetNewPosition(newX, newY);
            res = plateau.RecevoirPiece(piece, position);
        }

        plateau.PlacementPiece(piece, position);
        Console.WriteLine("La pièce à été placée sur le plateau.");
        joueur.RetirerPiece(piece);
        return true;
    }
}
