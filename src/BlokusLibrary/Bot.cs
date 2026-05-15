using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    public class Bot : Joueur
    {

        /// <summary>
        /// Constructeur du Joueur Bot.
        /// </summary>
        /// <param name="couleur"></param>
        public Bot(int couleur)
            : base(couleur) 
        {}


        /// <summary>
        /// Méthode qui permet au Joueur Bot de jouer un Tour (algorithme basique qui teste tout les possibilités de 
        /// </summary>
        /// <param name="plat"></param>
        public bool JouerUnTour(Plateau plat)
        {
            bool res = false;
            Position pos = new Position(0, 0);
            foreach (Piece piece in Inventaire) {
                for (int x = 0; x < plat.plateau.GetLength(0); x++)
                {
                    for (int y = 0; y < plat.plateau.GetLength(1); y++)
                    {
                        pos.SetNewPosition(x, y);
                        res = plat.RecevoirPiece(piece, pos);
                        if (res)
                        {
                            plat.PlacementPiece(piece, pos);
                            RetirerPiece(piece);
                            return res;
                        }
                    }
                }
            }
            return res;
        }

        public override string ToString()
        {
            return "Bot";
        }
    }
}

