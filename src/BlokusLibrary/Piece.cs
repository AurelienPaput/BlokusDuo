using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

namespace BlokusLibrary
{
    /// <summary>
    /// A piece that can be played.
    /// </summary>
    public class Piece
    {
        public int Id => _id;
        private readonly int _id;

        private int _couleur;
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
        public ReadOnlyCollection<Position> LesCellules 
        { get; private init; }
        private readonly List<Position> _lesCellules;

        public Piece(List<Position> lesCellules, int id, int couleur)
        {
            this._id = id;
            this.Couleur = couleur;
            this._lesCellules = new List<Position>(lesCellules);
            LesCellules = new ReadOnlyCollection<Position>(this._lesCellules);
        }


        public void SeFaireTourner()
        {
            foreach (Position UneCellule in _lesCellules)
            {
                int ancienX = UneCellule.X;
                int ancienY = UneCellule.Y;
                
                UneCellule.SetNewPosition(ancienY, -ancienX);
            }
        }
        public void RetournerPiece()
        {
            foreach (Position cellule in _lesCellules)
            {
                cellule.SetNewPosition(-cellule.X, cellule.Y);
            }
        }

    }
}
