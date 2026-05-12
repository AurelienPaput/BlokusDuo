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
    }
}
