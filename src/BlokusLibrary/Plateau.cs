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

        /// <summary>
        /// Delegate qui notifie si le Plateau à été modifié.
        /// </summary>
        /// <param name="plateau"><see cref="Plateau"/> qui doit être mis dans les méthodes abonnées.</param>
        public delegate void PlateauModifie(Plateau plateau);
        public event PlateauModifie? OnPlateauModifie;

        /// <summary>
        /// <see cref="Cellule">s qui composent le <see cref="Plateau"/>.
        /// </summary>
        public ObservableCollection<Cellule> Cells { get; } = new();

        /// <summary>
        /// Constructeur d'un <see cref="Plateau"/>.
        /// </summary>
        public Plateau()
        {
            plateau = new int[14, 14];
            plateau[4, 4] = -1;
            plateau[9, 9] = -1;
            AffectationDeCellule();
            OnPlateauModifie += SyncCells; 
        }

        /// <summary>
        /// Méthode qui permet de synchroniser l'état des cases du <see cref="Plateau"/> avec celle des <see cref="Cellule"/>s.
        /// </summary>
        /// <param name="p"><see cref="Plateau"/> sur lequel la synchronisation se fait.</param>
        public void SyncCells(Plateau p)
        {
            foreach (var cell in Cells)
                cell.Value = plateau[cell.Row, cell.Column];
        }

        /// <summary>
        /// Affecte une <see cref="Cellule"/> aux cases du <see cref="Plateau"/>.
        /// </summary>
        private void AffectationDeCellule()
        {
            for (int row = 0; row < 14; row++)
                for (int col = 0; col < 14; col++)
                    Cells.Add(new Cellule { Row = row, Column = col, Value = plateau[row, col] });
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

        /// <summary>
        /// Une méthode qui verifie que la position donnée est comprise dans la taille du plateau, et que la position de départ n'est pas déjà occupée.
        /// </summary>
        /// <param name="posi">La <see cref="Position"/> qui est vérifiée.</param>
        /// <returns><c>true</c> si la position est valide, <c>false</c> sinon.</returns>
        private bool PositionDePartValidee(Position posi)
        {
            if (posi.X < 0 || posi.X > 13 || posi.Y < 0 || posi.Y > 13) return false;
            if (plateau[posi.X, posi.Y] > 0) return false;
            return true;
        }

        /// <summary>
        /// Méthode qui vérifie si les cellules d'une pièce ont des positions valides par rapport a la grille du Plateau, et ne chevauchent pas une autre pièce.
        /// </summary>
        /// <param name="cellules">Liste des cellules de la <see cref="Piece"/> dont on cherche à valider la position.</param>
        /// <returns><c>true</c> si chaque cellule est bien comprise dans le plateau, <c>false</c> sinon.</returns>
        private bool CellulesValides(List<(int x, int y)> cellules)
        {
            foreach (var (x, y) in cellules)
            {
                if (x < 0 || x > 13 || y < 0 || y > 13) return false;
                if (plateau[x, y] > 0) return false;
            }
            return true;
        }

        /// <summary>
        /// Méthode qui vérifie si une pièce en touche une autre de la même couleur.
        /// </summary>
        /// <param name="cellules">Liste des cellules de la <see cref="Piece"/> dont on cherche à valider la position.</param>
        /// <param name="col">Couleur dont on vérifie la présence sur le positions.</param>
        /// <returns><c>true</c> si deux pièces de la même coleurs sont adjacentes, <c>false</c> sinon.</returns>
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

        /// <summary>
        /// Méthode qui vérifie si une pièce en touche une autre de la même couleur via une diagonale, ou se trouve sur le point de Départ.
        /// </summary>
        /// <param name="cellules">Liste des cellules de la <see cref="Piece"/> dont on cherche à valider la position.</param>
        /// <param name="col">Couleur dont on vérifie la présence sur les positions.</param>
        /// <returns><c>true</c> si la pièce en diagonale à la même couleur, ou si la pièce placée est mise sur le point de départ, <c>false</c> sinon.</returns>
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
