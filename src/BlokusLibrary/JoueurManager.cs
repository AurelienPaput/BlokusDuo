/*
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
        public Joueur JoueurCourant { get; set; }
        public Joueur Joueur2 { get; private set;  }

        public JoueurManager(Joueur joueur1, Joueur joueur2)
        {
            JoueurCourant = joueur1;
            Joueur2 = joueur2;
        }

        public void ChangerDeJoueur(Joueur joueur)
        {
            if (JoueurCourant == joueur)
            {
                JoueurCourant = (joueur == Joueur2) ? getAutreJoueur() : Joueur2;
            }
            else
            {
                JoueurCourant = joueur;
            }
        }

        private Joueur getAutreJoueur()
        {
            return (JoueurCourant == Joueur2) ? Joueur2 : JoueurCourant;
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

*/