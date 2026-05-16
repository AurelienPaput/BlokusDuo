using System;
using System.Collections.Generic;
using System.Text;
using BlokusLibrary;

namespace BlokusDuoTest
{
    public class PositionTest
    {
        [Fact]
        public void CreePosition_Succes()
        {
            //Arrange
            int x = 3;
            int y = 5;

            //Act
            Position p1 = new Position(x, y);

            //Assert
            Assert.Equal(3, p1.X);
            Assert.Equal(5, p1.Y);
        }

        [Fact]
        public void CreePosition_CoordNegatives_Succes()
        {
            //Arrange
            int x = -3;
            int y = -5;

            //Act
            Position p1 = new Position(x, y);

            //Assert
            Assert.Equal(-3, p1.X);
            Assert.Equal(-5, p1.Y);
        }

        [Fact]
        public void SetNewPosition_Succes()
        {
            //Arrange
            Position p1 = new Position(0, 0);

            //Act
            p1.SetNewPosition(4, 7);

            //Assert
            Assert.Equal(4, p1.X);
            Assert.Equal(7, p1.Y);
        }

        [Fact]
        public void SetNewPosition_CoordNegatives_Succes()
        {
            //Arrange
            Position p1 = new Position(0, 0);

            //Act
            p1.SetNewPosition(-4, -7);

            //Assert
            Assert.Equal(-4, p1.X);
            Assert.Equal(-7, p1.Y);
        }

        [Fact]
        public void Equals_MemeCoordonnees_RetourneTrue()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            Position p2 = new Position(3, 5);

            //Act
            bool result = p1.Equals(p2);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void Equals_CoordonnesDifferentes_RetourneFalse()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            Position p2 = new Position(1, 2);

            //Act
            bool result = p1.Equals(p2);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void Equals_Null_RetourneFalse()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            Position? p2 = null;

            //Act
            bool result = p1.Equals(p2);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void Equals_MemeReference_RetourneTrue()
        {
            //Arrange
            Position p1 = new Position(3, 5);

            //Act
            bool result = p1.Equals(p1);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void Equals_TypeDifferent_RetourneFalse()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            object autreObjet = "pas une position";

            //Act
            bool result = p1.Equals(autreObjet);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void GetHashCode_MemeCoordonnees_MemHashCode()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            Position p2 = new Position(3, 5);

            //Act
            int hash1 = p1.GetHashCode();
            int hash2 = p2.GetHashCode();

            //Assert
            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void GetHashCode_CoordonneesDifferentes_HashCodeDifferent()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            Position p2 = new Position(1, 2);

            //Act
            int hash1 = p1.GetHashCode();
            int hash2 = p2.GetHashCode();

            //Assert
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void Equals_Object_MemeCoordonnees_RetourneTrue()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            object p2 = new Position(3, 5);

            //Act
            bool result = p1.Equals(p2);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void Equals_Object_Null_RetourneFalse()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            object? o = null;

            //Act
            bool result = p1.Equals(o);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void Equals_Object_MemeReference_RetourneTrue()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            object p2 = p1;

            //Act
            bool result = p1.Equals(p2);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void Equals_Position_AutreEstNull_RetourneFalse()
        {
            //Arrange
            Position p1 = new Position(3, 5);
            Position? p2 = null;

            //Act
            bool result = p1.Equals(p2);

            //Assert
            Assert.False(result);
        }
    }
}
