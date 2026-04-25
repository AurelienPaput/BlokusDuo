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
        int[,] plateau;
        bool estBloque = false;

        public Plateau()
        {
            plateau = new int[14, 14];
            plateau[4, 4] = -1;
            plateau[9, 9] = -1;
        }

        public bool RecevoirPiece(Piece p, Position posi)
        {
            int col = p.Couleur;

            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false; //Place une pièce en dehors du plateau
            if (plateau[posi.X, posi.Y] >= 0) return false; //Centre occupé
            foreach (Position pos in p.LesCellules)
            {
                if (posi.X + pos.X > 13 || posi.X + pos.X < 0 || posi.Y + pos.Y > 13 || posi.Y + pos.Y < 0) return false; //La pièce dépasse
                if (plateau[posi.X + pos.X, posi.Y + pos.Y] >= 0) return false; //Une case de la pièce est occupé
            }
            foreach (Position pos in p.LesCellules)
            {
                int x = posi.X + pos.X;
                int y = posi.Y + pos.Y;
                //if (x == 0 && y == 0 && (plateau || ))
            }
            return false;
        }
    }
}
    