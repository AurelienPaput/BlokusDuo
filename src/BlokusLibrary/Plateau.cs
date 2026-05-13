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
            int[] dx = { -1, 0, 1, 0 };
            int[] dy = { 0, -1, 0, 1 };
            int[] ddx = { -1, 1, -1, 1 };
            int[] ddy = { -1, -1, 1, 1 };

            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false;
            if (plateau[posi.X, posi.Y] > 0) return false;

            var cellules = p.LesCellules
                .Select(pos => (x: posi.X + pos.X, y: posi.Y + pos.Y))
                .ToList();

            if (cellules.Any(c => c.x < 0 || c.x > 13 || c.y < 0 || c.y > 13)) return false;
            if (cellules.Any(c => plateau[c.x, c.y] > 0)) return false;

            // Aucun voisin orthogonal de même couleur
            bool AdjacentMemeCouleur(int x, int y) =>
                Enumerable.Range(0, 4).Any(i =>
                {
                    int nx = x + dx[i], ny = y + dy[i];
                    return nx >= 0 && nx <= 13 && ny >= 0 && ny <= 13 && plateau[nx, ny] == col;
                });

            if (cellules.Any(c => AdjacentMemeCouleur(c.x, c.y))) return false;

            // Case départ ou diagonale de même couleur
            bool DiagonaleValide(int x, int y) =>
                plateau[x, y] == -1 ||
                Enumerable.Range(0, 4).Any(i =>
                {
                    int nx = x + ddx[i], ny = y + ddy[i];
                    return nx >= 0 && nx <= 13 && ny >= 0 && ny <= 13 && plateau[nx, ny] == col;
                });

            return cellules.Any(c => DiagonaleValide(c.x, c.y));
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
