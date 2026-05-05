using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// The manager for the players of the game.
    /// </summary>
    public class JoueurManager
    {
        public Joueur JoueurCourant { get; private set; }
        public Joueur Joueur1 { get; private init; }
        public Joueur Joueur2 { get; private init;  }

        public JoueurManager(Joueur joueur1, Joueur joueur2)
        {
            Joueur1 = joueur1;
            Joueur2 = joueur2;
            JoueurCourant = Joueur1;
        }

        public void ChangerDeJoueur()
        {
            if (JoueurCourant == Joueur1)
            {
                JoueurCourant = Joueur2;
            }
            else
            {
                JoueurCourant = Joueur1;
            }
        }

        public bool EstBlocke(Plateau plateau)
        {
            if (JoueurCourant.InventaireVide())
            {
                return true;
            }
            foreach (Piece piece in JoueurCourant.inventaire)
            {
                for(int x = 0; x < 14; x++)
                {
                    for (int y = 0; y < 14; y++)
                    {
                        Position pos = new Position(x, y);
                        if (plateau.RecevoirPiece(piece, pos))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
    }
}
