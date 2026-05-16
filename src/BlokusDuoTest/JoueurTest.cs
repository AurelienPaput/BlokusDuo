using BlokusLibrary;
using System.IO.Pipelines;

namespace BlokusDuoTest
{
    public class JoueurTest
    {
        [Fact]
        public void Creation_Humain_Valide()
        {
            //Arrange && Act
            var j1 = new Humain(1);

            //Assert
            Assert.Equal(1, j1.Couleur);
        }

        [Fact]
        public void Creation_Humain_CouleurInvalide()
        {
            //Arrange && Act
            var act = () => new Humain(3);

            //Assert
            Assert.Throws<ArgumentException>(act);

        }

        [Fact]
        public void Creation_Bot_Valide()
        {
            //Arrange && Act
            var j1 = new Bot(1);

            //Assert
            Assert.Equal(1, j1.Couleur);
        }

        [Fact]
        public void Creation_Bot_CouleurInvalide()
        {
            //Arrange && Act
            var act = () => new Bot(3);

            //Assert
            Assert.Throws<ArgumentException>(act);

        }

        [Fact]
        public void Inventaire_NonVide()
        {
            //Arrange && Act
            var j1 = new Humain(1);

            //Assert
            Assert.False(j1.InventaireVide());
        }

        [Fact]
        public void Inventaire_Vide()
        {
            //Arrange
            var j1 = new Humain(1);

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
            var j1 = new Humain(1);

            //Act 
            j1.ModifierScore(j1.Inventaire[0]);

            //Assert
            Assert.Equal(-88, j1.Score);
        }

        [Fact]
        public void DernierePieceChangee()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            Piece p;
            p = j1.Inventaire[0];
            j1.RetirerPiece(p);

            //Assert
            Assert.Equal(p, j1.DernierePiecePosee);
        }

        [Fact]
        public void RecherchePieceReussie()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            Piece p;
            int pos;
            p = j1.Inventaire[0];
            pos = j1.RechercherPiece(p.Id);

            //Assert
            Assert.Equal(0, pos);
        }

        [Fact]
        public void RecherchePieceRatee()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            Piece p;
            int pos;
            p = j1.Inventaire[0];
            j1.RetirerPiece(p);
            pos = j1.RechercherPiece(p.Id);

            //Assert
            Assert.Equal(-1, pos);
        }

        [Fact]
        public void RetirerPieceReussi()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            Piece p;
            bool res;
            p = j1.Inventaire[0];
            res = j1.RetirerPiece(p);

            //Assert
            Assert.True(res);
        }

        [Fact]
        public void RetirerPieceEchec()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            Piece p;
            bool res;
            p = j1.Inventaire[0];
            j1.RetirerPiece(p);
            res = j1.RetirerPiece(p);

            //Assert
            Assert.False(res);
        }

        [Fact]
        public void AjoutBonusIdNegatif()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            j1.AjouterBonus();

            //Assert
            Assert.Equal(-89, j1.Score);
        }

        [Fact]
        public void AjoutBonusInventaireNonVide()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            j1.RetirerPiece(j1.Inventaire[0]);
            j1.AjouterBonus();

            //Assert
            Assert.Equal(-88, j1.Score);
        }

        [Fact]
        public void AjoutBonusIdDiff1()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            List<Piece> test = new List<Piece>();
            foreach (Piece p in j1.Inventaire)
            {
                test.Add(p);
            }

            foreach (Piece p in test)
            {
                j1.RetirerPiece(p);
            }
            j1.AjouterBonus();

            //Assert
            Assert.Equal(15, j1.Score);
        }

        [Fact]
        public void AjoutBonusIdEgal1()
        {
            //Arrange
            var j1 = new Humain(1);

            //Act
            Piece CubeSolo = j1.Inventaire[0];
            List<Piece> test = new List<Piece>();
            foreach (Piece p in j1.Inventaire)
            {
                test.Add(p);
            }
            test.Remove(CubeSolo);

            foreach (Piece p in test)
            {
                j1.RetirerPiece(p);
            }
            j1.RetirerPiece(CubeSolo);
            j1.AjouterBonus();

            //Assert
            Assert.Equal(20, j1.Score);
        }

        [Fact]
        public void JouerUnTourReussite()
        {
            //Arrange
            var j1 = new Bot(1);
            var plateau = new Plateau();

            //Act
            bool res = j1.JouerUnTour(plateau);

            //Assert
            Assert.True(res);
        }

        [Fact]
        public void JouerUnTourEchec()
        {
            //Arrange
            var j1 = new Bot(1);
            var j2 = new Humain(2);
            Plateau plateauBloque = new Plateau();


            //Act
            plateauBloque.PlacementPiece(j2.Inventaire[0], new Position(4, 4));
            plateauBloque.PlacementPiece(j2.Inventaire[0], new Position(9, 9));
            bool res = j1.JouerUnTour(plateauBloque);

            //Assert
            Assert.False(res);
        }

        [Fact]
        public void ToStringFonctionnelJoueur()
        {
            //Arrange && Act
            var j1 = new Joueur(1);

            //Assert 
            Assert.Equal("Joueur", j1.ToString());
        }

        [Fact]
        public void ToStringFonctionnelHumain()
        {
            //Arrange && Act
            var j1 = new Humain(1);

            //Assert 
            Assert.Equal(j1.Pseudonyme, j1.ToString());
        }

        [Fact]
        public void ToStringFonctionnelBot()
        {
            //Arrange && Act
            var j1 = new Bot(1);

            //Assert 
            Assert.Equal("Bot", j1.ToString());
        }
    }
}
