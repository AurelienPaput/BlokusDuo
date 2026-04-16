using System;
using System.Collections.Generic;
using System.Text;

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
        public IReadOnlyList<Cellule> LesCellules => lesCellules;
        private readonly List<Cellule> lesCellules;

        public Piece(List<Cellule> lesCellules, int id, int couleur)
        {
            this.id = id;
            if (couleur != 1 && couleur != 0)
            {
                throw new ArgumentException("La valeur pour la couleur ne peut être que 0 ou 1");
            }
            this.Couleur = couleur;
            this.lesCellules = new List<Cellule>(lesCellules);
        }


        public void SeFaireTourner()
        {
            foreach (Cellule cellule in lesCellules)
            {
                int ancienX = cellule.PositionCellule.x;
                int ancienY = cellule.PositionCellule.y;

                cellule.PositionCellule.x = ancienY;
                cellule.PositionCellule.y = -ancienX;
            }
        }
        public void RetournerPiece()
        {
            foreach (Cellule cellule in lesCellules)
            {
                cellule.PositionCellule.x = -cellule.PositionCellule.x;
            }
        }

    }
}
