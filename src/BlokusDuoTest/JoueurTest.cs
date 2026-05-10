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
            //Arrange
            var j1 = new Joueur(1);

            //Act
            List<Piece> test = new List<Piece>();
            foreach (Piece p in j1.Inventaire)
            {
                test.Add(p);
            }

            foreach(Piece p in test)
            {
                j1.RetirerPiece(p);
            }

            //Assert
            Assert.True(j1.InventaireVide());
        }

        [Fact]
        public void ModificationScore()
        {
            //Arrange
            var j1 = new Joueur(1);

            //Act 
            j1.ModifierScore(j1.Inventaire[0]);

            //Assert
            Assert.Equal(-88, j1.Score);
        }
    }
}
