using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Linq;

namespace BlokusLibrary
{
    /// <summary>
    /// La grille sur laquelle se joue le jeu.
    /// </summary>
    public class Plateau
    {
        /// <summary>
        /// Le tableau d'entier à double entrées représentant le <see cref="Plateau"/> de jeu.
        /// </summary>
        public int[,] plateau;

        public delegate void PlateauModifie(Plateau plateau);
        public event PlateauModifie? OnPlateauModifie;

        /// <summary>
        /// Constructeur d'un <see cref="Plateau"/>.
        /// </summary>
        public Plateau()
        {
            plateau = new int[14, 14];
            plateau[4, 4] = -1;
            plateau[9, 9] = -1;
        }

        /// <summary>
        /// Méthode pour permettre au <see cref="Plateau"/> de définir si il peut recevoir ou Non une pièce à la position donnée.
        /// </summary>
        /// <param name="p"><see cref="Piece"/> que l'on essaye de placer dans le plateau.</param>
        /// <param name="posi"><see cref="Position"/> de la pièce qu'on essaye de placer.</param>
        /// <returns> <c>true</c> si la pièce peut être placée à cette position, <c>false</c> sinon.</returns>
        public bool RecevoirPiece(Piece p, Position posi)
        {
            if (!PositionDePartValidee(posi)) return false;

            var cellules = p.LesCellules
                .Select(pos => (x: posi.X + pos.X, y: posi.Y + pos.Y))
                .ToList();

            if (!CellulesValides(cellules)) return false;
            if (AdjacenceInvalide(cellules, p.Couleur)) return false;
            if (!DiagonaleOuDepartValide(cellules, p.Couleur)) return false;

            return true;
        }

        private bool PositionDePartValidee(Position posi)
        {
            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false;
            if (plateau[posi.X, posi.Y] > 0) return false;
            return true;
        }

        private bool CellulesValides(List<(int x, int y)> cellules)
        {
            foreach (var (x, y) in cellules)
            {
                if (x < 0 || x > 13 || y < 0 || y > 13) return false;
                if (plateau[x, y] > 0) return false;
            }
            return true;
        }

        private bool AdjacenceInvalide(List<(int x, int y)> cellules, int col)
        {
            foreach (var (x, y) in cellules)
            {
                if (x > 0 && plateau[x - 1, y] == col) return true;
                if (x < 13 && plateau[x + 1, y] == col) return true;
                if (y > 0 && plateau[x, y - 1] == col) return true;
                if (y < 13 && plateau[x, y + 1] == col) return true;
            }
            return false;
        }

        private bool DiagonaleOuDepartValide(List<(int x, int y)> cellules, int col)
        {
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
        /// <summary>
        /// Méthode qui permet de placer la pièce sur la plateau de jeu via des évènements.
        /// </summary>
        /// <param name="p"> <see cref="Piece"/> p à placer dans le plateau. </param>
        /// <param name="posi"> <see cref="Position"/> posi ou placer la pièce dans le plateau. </param>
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
