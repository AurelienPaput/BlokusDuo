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
        public int Id => id;
        private readonly int id;

        private int couleur;
        public int Couleur
        {
            get => couleur;
            set
            {
                if (value != 1 && value != 2)
                {
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 1 ou 2");
                }
                couleur = value;
            }
        }
        public ReadOnlyCollection<Position> LesCellules 
        { get; private init; }
        private readonly List<Position> lesCellules;

        public Piece(List<Position> lesCellules, int id, int couleur)
        {
            ArgumentNullException.ThrowIfNull(lesCellules);
            this.id = id;
            this.couleur = couleur;
            this.lesCellules = new List<Position>(lesCellules);
            LesCellules = new ReadOnlyCollection<Position>(this.lesCellules);
        }


        public void SeFaireTourner()
        {
            foreach (Position UneCellule in lesCellules)
            {
                int ancienX = UneCellule.X;
                int ancienY = UneCellule.Y;
                
                UneCellule.SetNewPosition(ancienY, -ancienX);
            }
        }
        public void RetournerPiece()
        {
            foreach (Position cellule in lesCellules)
            {
                cellule.SetNewPosition(-cellule.X, cellule.Y);
            }
        }

    }
}
