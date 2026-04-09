using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BlokusLibrary
{
    /// <summary>
    /// A player for the game.
    /// </summary>
    internal class Joueur
    {
        /// <summary>
        /// Le pseudonyme du Joueur.
        /// </summary>
        /// <exception cref="ArgumentException">Renvoyée si le pseudonyme ne contient que des espaces vides, est null ou est vide.</exception>
        public string Pseudo
        {

            get => Pseudo;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("Le pseudonyme ne peut pas être null, vide ou contenir uniquement des espaces vides.");
                }
                Pseudo = value;
            }
        }

        /// <summary>
        /// La valeur (en entier) pour différencier la couleur d'un joueur A et un joueur B.
        /// </summary>
        /// <exception cref="ArgumentException">Renvoyée si la valeur pour la couleur n'est pas correcte.</exception>
        int Couleur
        {
            get => Couleur;
            set
            {
                if (value != 1 || value != 0)
                {
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 0 ou 1");
                }
                Couleur = value;
            }
        }

        /// <summary>
        /// Le score actuel du joueur.
        /// </summary>
        int Score
        {
            get => Score;
            set
            {
                Score = value;
            }
        }

        /// <summary>
        /// L'inventaire de pièces du joueur.
        /// </summary>
        Piece[] inventaire;

        /// <summary>
        /// Constructeur de Joueur.
        /// </summary>
        /// <param name="pseudo">Pseudonyme du joueur.</param>
        /// <param name="couleur">Couleur du joueur.</param>
        Joueur(string pseudo, int couleur)
        {
            Pseudo = pseudo;
            Couleur = couleur;
            inventaire = new Piece[21];
        }

        /// <summary>
        /// Constructeur de Joueur.
        /// </summary>
        /// <param name="couleur">Couleur du joueur.</param>
        Joueur(int couleur)
        {
            Pseudo = "Joueur";
            Couleur = couleur;
            inventaire = new Piece[21];
        }

        /// <summary>
        /// Méthode qui vérifie si l'inventaire de pièces du joueur est vide ou non.
        /// </summary>
        /// <returns>Renvoie true si l'inventaire est vide, false sinon.</returns>
        bool InventaireVide()
        {
            if (inventaire == null || inventaire.Length == 0)
            {
                return true;
            }
            return false;
        }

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
    }

}
