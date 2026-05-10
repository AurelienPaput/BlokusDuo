using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// Classe pour gérer les Joueurs en partie.
    /// </summary>
    public class JoueurManager
    {
        /// <summary>
        /// Joueur dont c'est le tour.
        /// </summary>
        public Joueur JoueurCourant { get; set; }
        
        /// <summary>
        /// Joueur qui attend son tour.
        /// </summary>
        public Joueur Joueur2 { get; private set;  }

        /// <summary>
        /// Constructeur de JoueurManager
        /// </summary>
        /// <param name="joueur1">Objet de classe Joueur qui représente un des deux joueurs.</param>
        /// <param name="joueur2">Objet de classe Joueur qui représente un des deux joueurs.</param>
        public JoueurManager(Joueur joueur1, Joueur joueur2)
        {
            JoueurCourant = joueur1;
            Joueur2 = joueur2;
        }

        /// <summary>
        /// Méthode pour changer JoueurCourant avec le nouveau Joueur dont c'est le tour.
        /// </summary>
        /// <param name="joueur"></param>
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Joueur getAutreJoueur()
        {
            return (JoueurCourant == Joueur2) ? Joueur2 : JoueurCourant;
        }

        /// <summary>
        /// Méthode pour savoir si JoueurCourant ne peux plus jouer.
        /// </summary>
        /// <param name="plateau">Le plateau de jeu sur lequel se passe la partie.</param>
        /// <returns>True si JoueurCourant est bloqué, false sinon.</returns>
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
