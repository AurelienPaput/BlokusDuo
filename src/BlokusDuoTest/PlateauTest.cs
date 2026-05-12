using System;
using System.Collections.Generic;
using System.Text;
using BlokusLibrary;

namespace BlokusDuoTest
{
    public class PlateauTest
    {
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
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi);

            // Assert
            Assert.False(resultat);
        }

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
            // Act
            bool resultat = plateau.RecevoirPiece(piece1, posi2);

            // Assert
            Assert.False(resultat);
        }
    }
}
