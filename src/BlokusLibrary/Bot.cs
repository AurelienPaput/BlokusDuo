<<<<<<< HEAD
﻿using System;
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
        public override void JouerUnTour(Plateau plat)
        {
            Position pos = new Position(0, 0);
            foreach (Piece piece in Inventaire)
            {
                for (int x = 0; x < plat.plateau.GetLength(0); x++)
                {
                    for (int y = 0; y < plat.plateau.GetLength(1); y++)
                    {
                        pos.SetNewPosition(x, y);
                        plat.RecevoirPiece(piece, pos);
                    }
                }
            }

        }

    }
}
=======
﻿using System;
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
        { }


        /// <summary>
        /// Méthode qui permet au Joueur Bot de jouer un Tour (algorithme basique qui teste tout les possibilités de 
        /// </summary>
        /// <param name="plat"></param>

        /* Code commenté tant que Plateau n'est pas bon
        public void jouerUnTour(Plateau plat)
        {
            foreach (Piece piece in Inventaire)
            {
                for (int x = 0; x < plat.plateau.GetLength(0); x++)
                {
                    for(int y = 0; y < plat.plateau.GetLength(1); y++)
                    {
                        plat.RecevoirPiece(piece,new Position(x,y));
                    }
                }
            }
        } 
        */

    }
}

>>>>>>> origin/Program
