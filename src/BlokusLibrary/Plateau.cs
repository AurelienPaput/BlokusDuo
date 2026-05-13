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
            bool diag = false;
            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false; //Place une pièce en dehors du plateau
            if (plateau[posi.X, posi.Y] > 0) return false; //Centre occupé
            foreach (Position pos in p.LesCellules)
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;

                if (x > 13 || x < 0 ||
                   y > 13 || y < 0)
                    return false; //La pièce dépasse

                if (plateau[x, y] > 0) return false; //Une case de la pièce est occupé
            }

            //adjacence
            foreach (Position pos in p.LesCellules) //coins
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;

                if (x == 0 && y == 0 &&
                   (plateau[x + 1, y] == col || plateau[x, y + 1] == col))
                    return false; // haut gauche

                if (x == 13 && y == 0 &&
                   (plateau[x - 1, y] == col || plateau[x, y + 1] == col))
                    return false; // haut droit

                if (x == 0 && y == 13 &&
                   (plateau[x + 1, y] == col || plateau[x, y - 1] == col))
                    return false; // bas gauche

                if (x == 13 && y == 13 &&
                   (plateau[x - 1, y] == col || plateau[x, y - 1] == col))
                    return false; // bas droit
            }
            foreach (Position pos in p.LesCellules) // cotés
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;
                if (x >= 1 && x <= 12 && y == 0 &&
                   (plateau[x - 1, y] == col || plateau[x + 1, y] == col ||
                   plateau[x, y + 1] == col))
                    return false;//Horizontal haut
                if (x >= 1 && x <= 12 && y == 13 &&
                   (plateau[x - 1, y] == col || plateau[x + 1, y] == col ||
                   plateau[x, y - 1] == col))
                    return false;//Horizontal bas

                if (x == 0 && y >= 1 && y <= 12 &&
                   (plateau[x, y + 1] == col || plateau[x, y - 1] == col ||
                   plateau[x + 1, y] == col))
                    return false;//Verticale gauche
                if (x == 13 && y >= 1 && y <= 12 &&
                   (plateau[x, y + 1] == col || plateau[x, y - 1] == col ||
                   plateau[x - 1, y] == col))
                    return false;//Verticale droite
            }
            foreach (Position pos in p.LesCellules) // cas général
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;

                if (x >= 1 && x <= 12 &&
                    y >= 1 && y <= 12 &&
                    (plateau[x, y - 1] == col || plateau[x + 1, y] == col ||
                    plateau[x, y + 1] == col || plateau[x - 1, y] == col))
                    return false;
            }
            //case départ
            foreach (Position pos in p.LesCellules)
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;
                if (plateau[x, y] == -1)
                {
                    diag = true;
                    break;
                }
            }
            //recherche diagonale
            if (diag == false)
            {
                foreach (Position pos in p.LesCellules) //coins
                {
                    int x = posi.X + pos.X;
                    int y = posi.Y + pos.Y;
                    if (x == 0 && y == 0 && plateau[x + 1, y + 1] == col) diag = true; //haut gauche
                    if (x == 13 && y == 0 && plateau[x - 1, y + 1] == col) diag = true; //haut droit
                    if (x == 0 && y == 13 && plateau[x + 1, y - 1] == col) diag = true; //bas gauche
                    if (x == 13 && y == 13 && plateau[x - 1, y - 1] == col) diag = true; //bas droit
                    if (diag == true) break;
                }
            }

            if (diag == false)
            {
                foreach (Position pos in p.LesCellules) // cotés
                {
                    int x = posi.X + pos.X;
                    int y = posi.Y + pos.Y;
                    if (x >= 1 && x <= 12 && y == 0 &&
                       (plateau[x - 1, y + 1] == col || plateau[x + 1, y + 1] == col))
                        diag = true; //haut
                    if (x >= 1 && x <= 12 && y == 13 &&
                        (plateau[x - 1, y - 1] == col || plateau[x + 1, y - 1] == col))
                        diag = true; //bas
                    if (y >= 1 && y <= 12 && x == 0 &&
                        (plateau[x + 1, y - 1] == col || plateau[x + 1, y + 1] == col))
                        diag = true; //gauche
                    if (y >= 1 && y <= 12 && x == 13 &&
                        (plateau[x - 1, y - 1] == col || plateau[x - 1, y + 1] == col))
                        diag = true; //droite
                    if (diag == true) break;
                }
            }
            if (diag == false)
            {
                foreach (Position pos in p.LesCellules) // cas général
                {
                    int x = posi.X + pos.X;
                    int y = posi.Y + pos.Y;
                    if (x >= 1 && x <= 12 &&
                        y >= 1 && y <= 12 &&
                        (plateau[x - 1, y - 1] == col || plateau[x + 1, y - 1] == col ||
                        plateau[x - 1, y + 1] == col || plateau[x + 1, y + 1] == col))
                        diag = true;
                    if (diag == true) break;
                }
            }
            //placement pièce
            if (diag == true)
            {
                return true;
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
