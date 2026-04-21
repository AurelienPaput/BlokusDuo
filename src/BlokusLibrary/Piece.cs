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
                if (value != 1 && value != 0)
                {
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 0 ou 1");
                }
                couleur = value;
            }
        }
        public ReadOnlyCollection<Cellule> LesCellules 
        { get; private init; }
        private readonly List<Cellule> lesCellules;

        public Piece(List<Cellule> lesCellules, int id, int couleur)
        {
            ArgumentNullException.ThrowIfNull(lesCellules);
            this.id = id;
            this.couleur = couleur;
            this.lesCellules = new List<Cellule>(lesCellules);
            LesCellules = new ReadOnlyCollection<Cellule>(this.lesCellules);
        }


        public void SeFaireTourner()
        {
            foreach (Cellule cellule in lesCellules)
            {
                int ancienX = cellule.PositionCellule.X;
                int ancienY = cellule.PositionCellule.Y;
                
                cellule.PositionCellule.Deplacer(ancienY, -ancienX);
            }
        }
        public void RetournerPiece()
        {
            foreach (Cellule cellule in lesCellules)
            {
                cellule.PositionCellule.Deplacer(-cellule.PositionCellule.X, cellule.PositionCellule.Y);
            }
        }

    }
}
