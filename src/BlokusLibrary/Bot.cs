using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// <see cref="Joueur"/> géré par un algoritme qui le fait jouer tout seul.
    /// </summary>
    [DataContract]
    public class Bot : Joueur
    {
        /// <summary>
        /// Constructeur sans paramètre requis par DataContractSerializer.
        /// </summary>
        public Bot() : base() { }

        /// <summary>
        /// Constructeur du Joueur <see cref="Bot"/>.
        /// </summary>
        public Bot(int couleur) : base(couleur) { }

        /// <summary>
        /// Méthode qui permet au Joueur <see cref="Bot"/> de jouer un tour.
        /// </summary>
        public Piece? JouerUnTour(Plateau plat)
        {
            foreach (Piece piece in Inventaire.Reverse())
            {
                for (int i = 0; i <= 1; i++)
                {
                    for (int j = 0; j <= 3; j++)
                    {
                        if (TesterEtPlacerPiece(plat, piece))
                            return piece;

                        piece.SeFaireTourner();
                    }
                    piece.RetournerPiece();
                }
            }
            return null;
        }

        private bool TesterEtPlacerPiece(Plateau plat, Piece piece)
        {
            Position pos = new Position(0, 0);

            for (int x = 0; x < plat.plateau.GetLength(0); x++)
            {
                for (int y = 0; y < plat.plateau.GetLength(1); y++)
                {
                    pos.SetNewPosition(x, y);
                    if (plat.RecevoirPiece(piece, pos))
                    {
                        plat.PlacementPiece(piece, pos);
                        RetirerPiece(piece);
                        return true;
                    }
                }
            }
            return false;
        }
        public override string ToString() => "Bot";
    }
}