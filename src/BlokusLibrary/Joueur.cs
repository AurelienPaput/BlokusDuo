using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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


        private int _couleur;
        /// <summary>
        /// La valeur (en entier) pour différencier la couleur d'un joueur A et un joueur B.
        /// </summary>
        /// <exception cref="ArgumentException">Renvoyée si la valeur pour la couleur n'est pas correcte.</exception>
        public int Couleur
        {
            get => _couleur;
            set
            {
                if (value != 1 && value != 2)
                {
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 1 ou 2");
                }
                _couleur = value;
            }
        }


        /// <summary>
        /// Le score actuel du joueur.
        /// </summary>
        private int _score;
        public int Score
        {
            get => _score;
            set => _score = value;
        }

        /// <summary>
        /// L'inventaire de pièces du joueur.
        /// </summary>
        public ReadOnlyCollection<Piece> Inventaire
        { get; private init; }
        private readonly List<Piece> inventaire;

        private Piece _dernierePiecePosee;
        public Piece DernierePiecePosee
        {
            get => _dernierePiecePosee;
            set => _dernierePiecePosee = value;
            
        }


        /// <summary>
        /// Constructeur de Joueur.
        /// </summary>
        /// <param name="couleur">Couleur du joueur.</param>
        public Joueur(int couleur)
        {
            this.Couleur = couleur;
            this._score = -89;
            this.inventaire = new List<Piece>(inventaire); //[A FAIRE] -> Faire en sorte de creer l'inventaire avec toutes les pieces de base.
            Inventaire = new ReadOnlyCollection<Piece>(this.inventaire);

            Position po1 = new Position(0, 0);                          //Crée une position afin de mettre une position pour la pièce "Non existante" pour DernierePiecePosee.
            _dernierePiecePosee = new Piece([po1], Couleur, -1);        //Cette Pièce ne sera jamais jouée, et empechera l'utilisateur de gagner un bonus dès le début de la partie.
        }

        /// <summary>
        /// Méthode qui vérifie si l'inventaire de pièces du joueur est vide ou non.
        /// </summary>
        /// <returns>Renvoie true si l'inventaire est vide, false sinon.</returns>
        public bool InventaireVide()
        {
            if (inventaire.Count == 0)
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

        /// <summary>
        /// Méthode pour ajouter un bonus en toute fin de partie.
        /// </summary>
        public void AjouterBonus()
        {
            if(DernierePiecePosee.Id == -1)
            {
                return;
            }
            if (!InventaireVide())
            {
                return;
            }
            if (InventaireVide() && DernierePiecePosee.Id != 1)
            {
                Score += 15;
            }

            if(InventaireVide() && DernierePiecePosee.Id == 1)
            {
                Score += 20;
            }
        }


    }
}