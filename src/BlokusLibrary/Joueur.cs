using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BlokusLibrary
{
    /// <summary>
    /// Un joueur du jeu
    /// </summary>
    public class Joueur
    {

        public int _Couleur => Couleur;

        /// <summary>
        /// La valeur (en entier) pour différencier la couleur d'un joueur A et un joueur B.
        /// </summary>
        /// <exception cref="ArgumentException">Renvoyée si la valeur pour la couleur n'est pas correcte.</exception>
        public int Couleur
        {
            get => _Couleur;
            set
            {
                if (value != 1 && value != 2)
                {
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 1 ou 2");
                }
                Couleur = value;
            }
        }

        /// <summary>
        /// Le score actuel du joueur.
        /// </summary>
        public int Score
        {
            get => Score;
            set
            {
                Score = -89;
            }
        }

        /// <summary>
        /// L'inventaire de pièces du joueur.
        /// </summary>
        public Piece[] inventaire;

        public Piece? dernierePiecePosee;

        /// <summary>
        /// Constructeur de Joueur.
        /// </summary>
        /// <param name="couleur">Couleur du joueur.</param>
        public Joueur(int couleur)
        {
            Couleur = couleur;
            inventaire = new Piece[21];
            dernierePiecePosee = null;
        }

        /// <summary>
        /// Méthode qui vérifie si l'inventaire de pièces du joueur est vide ou non.
        /// </summary>
        /// <returns>Renvoie true si l'inventaire est vide, false sinon.</returns>
        public bool InventaireVide()
        {
            if (inventaire == null || inventaire.Length == 0)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Méthode qui ajoute au Score du Joueur le score correspondant de la pièce.
        /// </summary>
        /// <param name="p">La pièce dont on doit ajouter la valeur au score.</param>


        public void ModifierScore(Piece p)
        {
            Score += p.LesCellules.Count;
        }

        /*
        public void AjouterBonus()
        {

            if (InventaireVide() && dernierePiecePosee.Id != 1)
            {
                Score += 15;
            }

            else
            {
                Score += 20;
            }
        }
        */

    }
}



