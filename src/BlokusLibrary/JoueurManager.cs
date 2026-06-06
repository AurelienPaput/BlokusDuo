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
        /// Joueur fictif dont c'est le tour.
        /// </summary>
        public Joueur JoueurCourant { get; private set; }

        /// <summary>
        /// Joueur 1 de la partie en cours.
        /// </summary>
        public Joueur Joueur1 { get; private init; }
        /// <summary>
        /// Joueur 2 de la partie en cours.
        /// </summary>
        public Joueur Joueur2 { get; private init; }

        /// <summary>
        /// Constructeur de JoueurManager.
        /// </summary>
        /// <param name="joueur1">Objet de classe Joueur qui représente un des deux joueurs.</param>
        /// <param name="joueur2">Objet de classe Joueur qui représente un des deux joueurs.</param>
        public JoueurManager(Joueur joueur1, Joueur joueur2)
        {
            Joueur1 = joueur1;
            Joueur2 = joueur2;
            JoueurCourant = Joueur1;

        }


        /// <summary>
        /// Constructeur de JoueurManager.
        /// </summary>
        /// <param name="history">Objet de classe GameHistory qui représente une partie enregistrer.</param>
        public JoueurManager(Joueur joueur1, Joueur joueur2, int joueurCourantIndex = 0)
        {
            Joueur1 = joueur1;
            Joueur2 = joueur2;
            JoueurCourant = joueurCourantIndex == 0 ? Joueur1 : Joueur2;
        }

        /// <summary>
        /// Méthode pour changer JoueurCourant avec le nouveau Joueur dont c'est le tour.
        /// </summary>Z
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

        /// <summary>
        /// Méthode pour savoir si JoueurCourant ne peux plus jouer.
        /// </summary>
        /// <param name="plateau">Le <see cref="Plateau"/> de jeu sur lequel se passe la partie.</param>
        /// <returns><c>True</c> si JoueurCourant est bloqué, <c>false</c> sinon.</returns>
        public bool EstBlocke(Plateau plateau)
        {
            if (JoueurCourant.InventaireVide())
                return true;

            foreach (Piece piece in JoueurCourant.Inventaire)
            {
                if (PiecePeutEtrePlacee(piece, plateau))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Méthode pour vérifier si une pièce peut être placée sur le <see cref="Plateau"/>.
        /// </summary>
        /// <param name="piece"><see cref="Piece"/> qu'on tente de placer.</param>
        /// <param name="plateau"><see cref="Plateau"/>sur lequel on tente de placer la pièce.</param>
        /// <returns><c>True</c> si la pièce peut être placée, <c>false</c> sinon.</returns>
        private bool PiecePeutEtrePlacee(Piece piece, Plateau plateau)
        {
            for (int retournement = 0; retournement < 2; retournement++)
            {
                for (int rotation = 0; rotation < 4; rotation++)
                {
                    if (TesterToutesPositions(piece, plateau))
                    {
                        RemettreEtatOriginal(piece, rotation, retournement);
                        return true;
                    }
                    piece.SeFaireTourner();
                }
                if (retournement == 0)
                    piece.RetournerPiece();
            }
            return false;
        }

        /// <summary>
        /// Méthode qui teste toutes les positions possibles pour une <see cref="Piece"> sur le <see cref="Plateau"/>.
        /// </summary>
        /// <param name="piece"><see cref="Piece"/> qu'on tente de placer.</param>
        /// <param name="plateau"><see cref="Plateau"/> sur lequel on tente de tester le placement.</param>
        /// <returns></returns>
        private bool TesterToutesPositions(Piece piece, Plateau plateau)
        {
            for (int x = 0; x < 14; x++)
            {
                for (int y = 0; y < 14; y++)
                {
                    if (plateau.RecevoirPiece(piece, new Position(x, y)))
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Méthode pour remettre une <see cref="Piece"/> dans sa position d'origine pour être conforme à l'affichage.
        /// </summary>
        /// <param name="piece"><see cref="Piece"/> qu'on va remettre correctement.</param>
        /// <param name="rotationActuelle">Rotation actuelle de la <see cref="Piece"/>.</param>
        /// <param name="retournement">Permet de savoir si le <see cref="Joueur"/> à pivoté la pièce ou non.</param>
        private void RemettreEtatOriginal(Piece piece, int rotationActuelle, int retournement)
        {
            for (int r = 0; r < 4 - rotationActuelle; r++)
                piece.SeFaireTourner();
            if (retournement == 1)
                piece.RetournerPiece();
        }
    }
}
