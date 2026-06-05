using System;
using System.Collections.Generic;
using System.Text;
using BlokusLibrary;

namespace BlokusDuoTest
{
    public class PlateauTest
    {
        /// <summary>
        /// Vérifie si la <see cref="Piece"/> ne peut pas être posée sur une <see cref="Position"/> X négative.
        /// </summary>
        [Fact]
        public void PiecePosee_SurPositionNegative_RetournFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(-1, 4);
            Piece piece = new Piece([posi],1,1);

            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
 
        }

        /// <summary>
        /// Vérifie si la <see cref="Piece"/> ne peut pas être posée sur une <see cref="Position"/> Y négative.
        /// </summary>
        [Fact]
        public void PiecePosee_SurPositionY_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(4, -1);
            Piece piece = new Piece([posi], 1, 1);

            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si la <see cref="Piece"/> ne peut pas être posée sur une <see cref="Position"/> X supérieur à 13.
        /// </summary>
        [Fact]
        public void PoseePiece_SurPositionXPlusDe13_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(14, 4);
            Position pos1 = new Position(0, 0);
            Piece piece = new Piece([pos1],1,1);

            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si la <see cref="Piece"/> ne peut pas être posée sur une <see cref="Position"/> Y supérieur à 13.
        /// </summary>
        [Fact]
        public void PoseePiece_SurPositionYPlusDe13_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(4, 14);
            Position pos1 = new Position(0, 0);
            Piece piece = new Piece([pos1],1,1);

            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si on ne peut pas placer deux <see cref="Piece"/>s sur une case de départ.
        /// </summary>
        [Fact]
        public void PoseePiece_centreOccupe_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(4, 4);
            Position pos1 = new Position(0, 0);
            Piece piece = new Piece([pos1], 1, 1);
            Piece piece1 = new Piece([pos1], 2, 1);
            plateau.RecevoirPiece(piece, posi);
            plateau.PlacementPiece(piece, posi);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si on ne peut pas poser une <see cref="Piece"/> sur la position de départ (4,4) qui dépasse du plateau en <see cref="Position"/> X.
        /// </summary>
        [Fact]
        public void PoseePiece_pieceDepasseXn1_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(4, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, 0);
            Position pos3 = new Position(-2, 0);
            Position pos4 = new Position(-3, 0);
            Position pos5 = new Position(-4, 0);
            Position pos6 = new Position(-5, 0);
            Piece piece = new Piece([pos1,pos2,pos3,pos4,pos5,pos6], 1, 1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si on ne peut pas poser une <see cref="Piece"/> sur la position de départ (9,9) qui dépasse du plateau en <see cref="Position"/> X.
        /// </summary>
        [Fact]
        public void PoseePiece_pieceDepasseX14_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(9, 9);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(1, 0);
            Position pos3 = new Position(2, 0);
            Position pos4 = new Position(3, 0);
            Position pos5 = new Position(4, 0);
            Position pos6 = new Position(5, 0);
            Piece piece = new Piece([pos1, pos2, pos3, pos4, pos5, pos6], 1, 1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si on ne peut pas poser une <see cref="Piece"/> sur la position de départ (4,4) qui dépasse du plateau en <see cref="Position"/> Y.
        /// </summary>
        [Fact]
        public void PoseePiece_pieceDepasseYn1_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(4, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(0, -1);
            Position pos3 = new Position(0, -2);
            Position pos4 = new Position(0, -3);
            Position pos5 = new Position(0, -4);
            Position pos6 = new Position(0, -5);
            Piece piece = new Piece([pos1, pos2, pos3, pos4, pos5, pos6], 1, 1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si on ne peut pas poser une <see cref="Piece"/> sur la position de départ (9,9) qui dépasse du plateau en <see cref="Position"/> Y.
        /// </summary>
        [Fact]
        public void PoseePiece_pieceDepasseY14_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(9, 9);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(0, 1);
            Position pos3 = new Position(0, 2);
            Position pos4 = new Position(0, 3);
            Position pos5 = new Position(0, 4);
            Position pos6 = new Position(0, 5);
            Piece piece = new Piece([pos1, pos2, pos3, pos4, pos5, pos6], 1, 1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie si on ne peut pas poser une <see cref="Piece"/> sur une autre pièce.
        /// </summary>
        [Fact]
        public void PoseePiece_caseSecondaireOccupe_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(3, 3);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, 0);
            Position pos3 = new Position(1, 0);
            Position pos4 = new Position(1, 1);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos1,pos3,pos4], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        //adjacences
        //coins
        /// <summary>
        /// Vérifie l'adjacence entre le Coin Haut Gauche du <see cref="Plateau"/> et une pièce à sa Droite.
        /// </summary>
        [Fact]
        public void Adjacence_coinHautGaucheD_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, -4);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Haut Gauche du <see cref="Plateau"/> et une pièce en dessous.
        /// </summary>
        [Fact]
        public void Adjacence_coinHautGaucheB_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-4, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Haut Droit du <see cref="Plateau"/> et une pièce à sa gauche.
        /// </summary>
        [Fact]
        public void Adjacence_coinHautDroitG_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, -4);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Haut Droit du <see cref="Plateau"/> et une pièce en dessous.
        /// </summary>
        [Fact]
        public void Adjacence_coinHautDroitB_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(9, -3);
            Position pos3 = new Position(13, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Bas Gauche du <see cref="Plateau"/> et une pièce à sa droite.
        /// </summary>
        [Fact]
        public void Adjacence_coinBasGaucheD_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, 9);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Bas Gauche du <see cref="Plateau"/> et une pièce au dessus.
        /// </summary>
        [Fact]
        public void Adjacence_coinBasGaucheH_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-4, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Bas Droit du <see cref="Plateau"/> et une pièce à sa gauche.
        /// </summary>
        [Fact]
        public void Adjacence_coinBasDroitG_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, 9);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le Coin Bas Droit du <see cref="Plateau"/> et une pièce au dessus.
        /// </summary>
        [Fact]
        public void Adjacence_coinBasDroitH_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(9, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
        //cotés
        [Fact]
        /// <summary>
        /// Vérifie l'adjacence entre le coté Haut du <see cref="Plateau"/> et une pièce à sa gauche.
        /// </summary>
        public void Adjacence_coteHautG_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, -4);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
        /// <summary>
        /// Vérifie l'adjacence entre le coté Haut du <see cref="Plateau"/> et une pièce à sa Droite.
        /// </summary>
        [Fact]
        public void Adjacence_coteHautD_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(1, -4);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
        /// <summary>
        /// Vérifie l'adjacence entre le coté Haut du <see cref="Plateau"/> et une pièce en dessous.
        /// </summary>
        [Fact]
        public void Adjacence_coteHautB_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(0, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
        /// <summary>
        /// Vérifie l'adjacence entre le coté bas du <see cref="Plateau"/> et une pièce à sa gauche.
        /// </summary>
        [Fact]
        public void Adjacence_coteBasG_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, 9);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
        /// <summary>
        /// Vérifie l'adjacence entre le coté bas du <see cref="Plateau"/> et une pièce à sa droite.
        /// </summary>
        [Fact]
        public void Adjacence_coteBasD_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(1, 9);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté bas du <see cref="Plateau"/> et une pièce au dessus.
        /// </summary>
        [Fact]
        public void Adjacence_coteBasH_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(0, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté gauche du <see cref="Plateau"/> et une pièce en dessous.
        /// </summary>
        [Fact]
        public void Adjacence_coteGaucheB_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-4, 1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté gauche du <see cref="Plateau"/> et une pièce au dessus.
        /// </summary>
        [Fact]
        public void Adjacence_coteGaucheH_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-4, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté gauche du <see cref="Plateau"/> et une pièce à sa droite.
        /// </summary>
        [Fact]
        public void Adjacence_coteGaucheD_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, 0);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté droit du <see cref="Plateau"/> et une pièce en dessous.
        /// </summary>
        [Fact]
        public void Adjacence_coteDroitB_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(9, 1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté droit du <see cref="Plateau"/> et une pièce au dessus.
        /// </summary>
        [Fact]
        public void Adjacence_coteDroitH_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(9, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre le coté droit du <see cref="Plateau"/> et une pièce à sa gauche.
        /// </summary>
        [Fact]
        public void Adjacence_coteDroitG_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, 0);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
        //cas général

        /// <summary>
        /// Vérifie l'adjacence entre une case du <see cref="Plateau"/> et une case au dessus.
        /// </summary>
        [Fact]
        public void Adjacence_generalH_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-2, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre une case du <see cref="Plateau"/> et une case à droite.
        /// </summary>
        [Fact]
        public void Adjacence_generalD_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, -2);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre une case du <see cref="Plateau"/> et une case en dessous.
        /// </summary>
        [Fact]
        public void Adjacence_generalB_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-2, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        /// <summary>
        /// Vérifie l'adjacence entre une case du <see cref="Plateau"/> et une case à Gauche.
        /// </summary>
        [Fact]
        public void Adjacence_generalG_RetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, -2);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }

        //Recherche Diagonale
        //coins
        /// <summary>
        /// Vérifie si la cellule en diagonale du Coin Haut Gauche du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coinHautGauche_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale du Coin Haut Droit du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coinHautDroit_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale du Coin Bas Gauche du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coinBasGauche_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale du Coin Bas Droit du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coinBasDroit_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }
        //cotés

        /// <summary>
        /// Vérifie si la cellule en diagonale en Bas à Gauche du coté Haut du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteHautBG_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en Bas à Droite du coté Haut du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteHautBD_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 0);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(1, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en Haut à Droite du coté Bas du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteBasHG_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en Haut à Droite du coté Bas du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteBasHD_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(4, 13);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(1, 8);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en Haut à Droite du coté Gauche du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteGaucheHD_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en Bas à Droite du coté Gauche du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteGaucheBD_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(0, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, 1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en Haut à Gauche du coté Droit du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteDroitHG_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en bas à Gauche du coté Droit du <see cref="Plateau"/> est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_coteDroitBG_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(13, 4);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(8, 1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }
        //cas général

        /// <summary>
        /// Vérifie si la cellule en diagonale en haut à Gauche d'une cellule est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_generalHG_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en haut à droite d'une cellule est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_generalHD_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, -3);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en bas à gauche d'une cellule est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_generalBG_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-3, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale en bas à droite d'une cellule est occupée.
        /// </summary>
        [Fact]
        public void Diagonale_generalBD_RetourneTrue()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi1 = new Position(4, 4);
            Position posi2 = new Position(2, 2);
            Position pos1 = new Position(0, 0);
            Position pos2 = new Position(-1, -1);
            Position pos3 = new Position(0, 0);
            Piece piece = new Piece([pos1, pos2], 1, 1);
            Piece piece1 = new Piece([pos3], 2, 1);
            plateau.RecevoirPiece(piece, posi1);
            plateau.PlacementPiece(piece, posi1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.True(resultat);
        }

        /// <summary>
        /// Vérifie si la cellule en diagonale d'une cellule est en dehors des bornes du Plateau.
        /// </summary>
        [Fact]
        public void Diagonale_general_HorsBorne()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(13, 13);
            Position pos = new Position(0, 0);
            Piece piece = new Piece([pos], 1, 1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }

        //Pas de case départ, de voisin ni de diagonale
        /// <summary>
        /// Vérifie que RecevoirPiece renvoie bien False si la pièce n'est pas posée sur une position de départ, et qu'elle n'a pas de diagonale occupée.
        /// </summary>
        [Fact]
        public void EchecFinalRetourneFalse()
        {
            // Arrange
            Plateau plateau = new Plateau();
            Position posi = new Position(7, 7);
            Position pos = new Position(0, 0);
            Piece piece = new Piece([pos], 1, 1);
            // Act
            bool resultat = plateau.RecevoirPiece(piece, posi);

            // Assert
            Assert.False(resultat);
        }
    }
}
