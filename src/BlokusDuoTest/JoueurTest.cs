using BlokusLibrary;
using System.IO.Pipelines;

namespace BlokusDuoTest
{
    public class JoueurTest
    {
        [Fact]
        public void Creation_Joueur_Valide()
        {
            //Arrange && Act
            var j1 = new Joueur(1);

            //Assert
            Assert.Equal(1, j1.Couleur);
        }

        [Fact]
        public void Creation_Joueur_CouleurInvalide()
        {
            //Arrange && Act
            var act = () => new Joueur(3);

            //Assert
            Assert.Throws<ArgumentException>(act);

        }

        [Fact]
        public void Inventaire_NonVide()
        {
            //Arrange && Act
            var j1 = new Joueur(1);

            //Assert
            Assert.False(j1.InventaireVide());
        }

        [Fact]
        public void Inventaire_Vide()
        {
            ////Arrange
            var j1 = new Joueur(1);

            //Act
            

            //Assert
            Assert.True(j1.InventaireVide());
        }
    }
}
