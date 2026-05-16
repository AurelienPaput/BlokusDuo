using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

namespace BlokusLibrary
{
    /// <summary>
    /// Une pièce du jeu BlokusDuo.
    /// </summary>
    public class Piece
    {
        /// <summary>
        /// L'identifiant représentant la pièce. (de 1 à 21)
        /// </summary>
        public int Id => _id;
        private readonly int _id;

        
        /// <summary>
        /// Couleur de la pièce.
        /// </summary>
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
        private int _couleur;

        /// <summary>
        /// Collection de Positions représentant les cellules qui composent une pièce. (chaque carré de couleur)
        /// </summary>
        public ReadOnlyCollection<Position> LesCellules 
        { get; private init; }
        private readonly List<Position> _lesCellules;

        /// <summary>
        /// Constructeur d'une pièce.
        /// </summary>
        /// <param name="lesCellules">Liste des <see cref="Position"/> des cellules par rapport au centre (0,0) de la pièce.</param>
        /// <param name="id">L'entier représentant l'Identifiant de la pièce.</param>
        /// <param name="couleur">L'entier représentant la couleur de la pièce.</param>
        public Piece(List<Position> lesCellules, int id, int couleur)
        {
            this._id = id;
            this.Couleur = couleur;
            this._lesCellules = new List<Position>(lesCellules);
            LesCellules = new ReadOnlyCollection<Position>(this._lesCellules);
        }

        /// <summary>
        /// Méthode qui modifie les valeurs des cellules pour tourner la pièce de 90°.
        /// </summary>
        public void SeFaireTourner()
        {
            foreach (Position UneCellule in _lesCellules)
            {
                int ancienX = UneCellule.X;
                int ancienY = UneCellule.Y;
                
                UneCellule.SetNewPosition(ancienY, -ancienX);
            }
        }

        /// <summary>
        /// Méthode qui modifie les valeurs des cellules pour obtenir l'image mirroir de la pièce.
        /// </summary>
        public void RetournerPiece()
        {
            foreach (Position cellule in _lesCellules)
            {
                cellule.SetNewPosition(-cellule.X, cellule.Y);
            }
        }

    }
}
