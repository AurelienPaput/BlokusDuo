using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

namespace BlokusLibrary
{
    /// <summary>
    /// The grid where the pieces can be placed
    /// </summary>
    public class Plateau
    {
        public int[,] plateau;

        public delegate void PlateauModifie(Plateau plateau);
        public event PlateauModifie? OnPlateauModifie;
        public Plateau()
        {
            plateau = new int[14, 14];
            plateau[4, 4] = -1;
            plateau[9, 9] = -1;
        }
        public bool RecevoirPiece(Piece p, Position posi)
        {
            int col = p.Couleur;

            // Hors plateau
            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false;
            if (plateau[posi.X, posi.Y] > 0) return false;

            // Précalcul des positions absolues
            var cellules = p.LesCellules
                .Select(pos => (x: posi.X + pos.X, y: posi.Y + pos.Y))
                .ToList();

            // Dépassement ou case occupée
            foreach (var (x, y) in cellules)
            {
                if (x < 0 || x > 13 || y < 0 || y > 13) return false;
                if (plateau[x, y] > 0) return false;
            }

            // Adjacence (aucun voisin orthogonal de même couleur)
            foreach (var (x, y) in cellules)
            {
                if (x > 0 && plateau[x - 1, y] == col) return false;
                if (x < 13 && plateau[x + 1, y] == col) return false;
                if (y > 0 && plateau[x, y - 1] == col) return false;
                if (y < 13 && plateau[x, y + 1] == col) return false;
            }

            // Case départ ou diagonale de même couleur
            foreach (var (x, y) in cellules)
            {
                if (plateau[x, y] == -1) return true;

                if (x > 0 && y > 0 && plateau[x - 1, y - 1] == col) return true;
                if (x < 13 && y > 0 && plateau[x + 1, y - 1] == col) return true;
                if (x > 0 && y < 13 && plateau[x - 1, y + 1] == col) return true;
                if (x < 13 && y < 13 && plateau[x + 1, y + 1] == col) return true;
            }

            return false;
        }

        public void PlacementPiece(Piece p, Position posi)
        {
            foreach (Position pos in p.LesCellules)
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;
                plateau[x, y] = p.Couleur;
            }
            OnPlateauModifie?.Invoke(this);
        }
    }
}
