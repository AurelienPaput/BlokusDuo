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

            // Directions orthogonales : gauche, haut, droite, bas
            int[] dx = { -1, 0, 1, 0 };
            int[] dy = { 0, -1, 0, 1 };

            // Directions diagonales : bas-gauche, bas-droite, haut-gauche, haut-droite
            int[] ddx = { -1, 1, -1, 1 };
            int[] ddy = { -1, -1, 1, 1 };

            // La position d'origine de la pièce est hors du plateau
            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false;

            // La case d'origine est déjà occupée
            if (plateau[posi.X, posi.Y] > 0) return false;

            // Calcul des positions absolues de chaque cellule de la pièce sur le plateau
            var cellules = p.LesCellules
                .Select(pos => (x: posi.X + pos.X, y: posi.Y + pos.Y))
                .ToList();

            // Au moins une cellule de la pièce dépasse les bords du plateau
            if (cellules.Any(c => c.x < 0 || c.x > 13 || c.y < 0 || c.y > 13)) return false;

            // Au moins une cellule de la pièce atterrit sur une case déjà occupée
            if (cellules.Any(c => plateau[c.x, c.y] > 0)) return false;

            // Vérifie si une cellule (x,y) a un voisin orthogonal de même couleur
            // (interdit par les règles : deux pièces du même joueur ne peuvent pas se toucher par les côtés)
            bool AdjacentMemeCouleur(int x, int y) =>
                Enumerable.Range(0, 4).Any(i =>
                {
                    int nx = x + dx[i], ny = y + dy[i];
                    return nx >= 0 && nx <= 13 && ny >= 0 && ny <= 13 && plateau[nx, ny] == col;
                });

            if (cellules.Any(c => AdjacentMemeCouleur(c.x, c.y))) return false;

            // Vérifie si une cellule (x,y) est sur la case de départ (-1)
            // ou touche en diagonale une pièce du même joueur
            // (obligatoire : chaque pièce doit être reliée aux autres par un coin)
            bool DiagonaleValide(int x, int y) =>
                plateau[x, y] == -1 ||
                Enumerable.Range(0, 4).Any(i =>
                {
                    int nx = x + ddx[i], ny = y + ddy[i];
                    return nx >= 0 && nx <= 13 && ny >= 0 && ny <= 13 && plateau[nx, ny] == col;
                });

            // Le placement est valide si au moins une cellule respecte la contrainte de diagonale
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
