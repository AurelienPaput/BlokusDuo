using BlokusLibrary;
using System.IO.Pipelines;

namespace BlokusDuoTest
{
    public class PieceTest
    {
        /// <summary>
        /// Vérifie la réussite de la création d'une <see cref="Piece">.
        /// </summary>
        [Fact]
        public void CreePiece_Succes()
        {
            //Arrange
            Position po1 = new Position(0, 0);
            Position po2 = new Position(0, 1);
            Position po3 = new Position(0, 2);
            Position po4 = new Position(0, 3);
            Position po8 = new Position(1, 3);

            //Act
            var piece = new Piece([po1, po2, po3, po4, po8], 1, 1);

            //Assert
            Assert.Equal(1, piece.Id);
            Assert.Equal(1, piece.Couleur);
            Assert.Equal(5, piece.LesCellules.Count);
        }

        /// <summary>
        /// Vérifie si l'exeption de mauvaise couleur est bien renvoyée.
        /// </summary>
        [Fact]
        public void CreePiece_CouleurInvalide_ThrowException()
        {
            //Arrange
            Position po1 = new Position(0, 0);
            Position po2 = new Position(0, 1);
            Position po3 = new Position(0, 2);
            Position po4 = new Position(0, 3);
            Position po8 = new Position(1, 3);

            //Act
            Action act = () => new Piece([po1, po2, po3, po4, po8], 1, 546541);

            // Assert
            Assert.Throws<ArgumentException>(act);
        }

        /// <summary>
        /// Vérifie si le fait de tourner une <see cref="Piece"> marche.
        /// </summary>
        [Fact]
        public void TournezPieceSucces()
        {
            //Arrange
            Position po1 = new Position(0, 0);
            Position po2 = new Position(0, 1);
            Position po3 = new Position(0, 2);
            Position po4 = new Position(0, 3);
            Position po8 = new Position(1, 3);
            Position po5 = new Position(1, 0);
            Position po6 = new Position(2, 0);
            Position po7 = new Position(3, 0);
            Position po9 = new Position(3, -1);
            Piece p1 = new Piece([po1, po2, po3, po4, po8], 1, 1);

            //Act
            p1.SeFaireTourner();

            //Assert
            Assert.Equal(p1.LesCellules[0], po1);
            Assert.Equal(p1.LesCellules[1], po5);
            Assert.Equal(p1.LesCellules[2], po6);
            Assert.Equal(p1.LesCellules[3], po7);
            Assert.Equal(p1.LesCellules[4], po9);
        }

        /// <summary>
        /// Vérifie si le fait de pivoter une <see cref="Piece"/> fonctionne.
        /// </summary>
        [Fact]
        public void RetournerPieceSucces()
        {
            //Arrange
            Position po1 = new Position(0, 0);
            Position po2 = new Position(0, 1);
            Position po3 = new Position(0, 2);
            Position po4 = new Position(0, 3);
            Position po8 = new Position(1, 3);
            Position poMiroir2 = new Position(0, 1);
            Position poMiroir3 = new Position(0, 2);
            Position poMiroir4 = new Position(0, 3);
            Position poMiroir8 = new Position(-1, 3);
            Piece p1 = new Piece([po1, po2, po3, po4, po8], 1, 1);

            //Act
            p1.RetournerPiece();

            //Assert
            Assert.Equal(p1.LesCellules[0], po1);
            Assert.Equal(p1.LesCellules[1], poMiroir2);
            Assert.Equal(p1.LesCellules[2], poMiroir3);
            Assert.Equal(p1.LesCellules[3], poMiroir4);
            Assert.Equal(p1.LesCellules[4], poMiroir8);
        }

        /// <summary>
        /// Vérifie si le set d'une couleur valide marche.
        /// </summary>
        [Fact]
        public void SetCouleur_Valide_Succes()
        {
            //Arrange
            Position po1 = new Position(0, 0);
            Piece p1 = new Piece([po1], 1, 1);

            //Act
            p1.Couleur = 2;

            //Assert
            Assert.Equal(2, p1.Couleur);
        }

        /// <summary>
        /// Verifie si le set d'une couleur invalide renvoie une exception.
        /// </summary>
        [Fact]
        public void SetCouleur_Invalide_ThrowException()
        {
            //Arrange
            Position po1 = new Position(0, 0);
            Piece p1 = new Piece([po1], 1, 1);

            //Act
            Action act = () => p1.Couleur = 99;

            //Assert
            Assert.Throws<ArgumentException>(act);
        }
    }
}
