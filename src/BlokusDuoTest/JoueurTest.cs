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

    }
}
