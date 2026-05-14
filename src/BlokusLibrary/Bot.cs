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
            Random rand = new Random();
            int pieceprise = rand.Next(1, inventaire.Count() - 1);
            for (int x = 0; x < plat.plateau.GetLength(0); x++)
            {
                for (int y = 0; y < plat.plateau.GetLength(1); y++)
                {
                    pos.SetNewPosition(x, y);
                    res = plat.RecevoirPiece(Inventaire[pieceprise], pos);
                    if (res)
                    {
                        plat.PlacementPiece(Inventaire[pieceprise], pos);
                        RetirerPiece(Inventaire[pieceprise]);
                        return true;
                    }
                    
                }     
            }
            return false;
        }
    }
}

