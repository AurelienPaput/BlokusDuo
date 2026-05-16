using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// <see cref="Joueur"/> géré par un algoritme qui le fait jouer tout seul.
    /// </summary>
    public class Bot : Joueur
    {

        /// <summary>
        /// Constructeur du Joueur <see cref="Bot"/>.
        /// </summary>
        /// <param name="couleur"></param>
        public Bot(int couleur)
            : base(couleur) 
        {}


        /// <summary>
        /// Méthode qui permet au Joueur <see cref="Bot"/> de jouer un tour. (algorithme basique qui teste toutes les possibilités de placement de pièce sur le plateau, sans tourner ou retourner la pièce)
        /// </summary>
        /// <param name="plat">Plateau sur lequel se joue la partie.</param>
        public bool JouerUnTour(Plateau plat)
        {
            bool res = false; //Résultat du placement de la pièce. Si c'est True, le tour du bot s'arrête, sinon, c'est que le bot ne peut plus placer de pièces.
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

