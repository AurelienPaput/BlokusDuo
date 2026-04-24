using BlokusLibrary;
using System.IO.Pipelines;

namespace BlokusDuoTest
{
    public class PieceTest
    {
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

        [Fact]
        public void CreePiece_CouleurInvalide_ThrowException()
        {
            //Arrange && Act
            Position po1 = new Position(0, 0);
            Position po2 = new Position(0, 1);
            Position po3 = new Position(0, 2);
            Position po4 = new Position(0, 3);
            Position po8 = new Position(1, 3);
            Position po5 = new Position(1, 0);
            Position po6 = new Position(2, 0);
            Position po7 = new Position(3, 0);
            Position po9 = new Position(3, -1);
            var act = () => new Piece([po1, po2, po3, po4, po8], 1, 546541);

            //Assert
            Assert.Throws<ArgumentException>(act);
        }
    }
}
