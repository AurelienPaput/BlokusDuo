using BlokusLibrary;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;

namespace BlokusDuoTest
{
	/*
    public class JoueurManagerTest()
	{
		[Fact]
		public void Constructeur_JoueurCourant_EstJoueur1()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);

			//Act
			JoueurManager manager = new JoueurManager(joueur1, joueur2);

			//Assert
			Assert.Equal(joueur1, manager.JoueurCourant);
		}

		[Fact]
		public void Constructeur_JoueurCourant_EstJoueur2()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);

			//Act
			JoueurManager manager = new JoueurManager(jouer1, joueur2);

			//Assert
			Assert.Equal(joueur2, manager.JoueurCourant);
		}

		[Fact]
		public void JoueurCourant_DevientJoueur2()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);
			JoueurManager manager = new JoueurManager(joueur1, joueur2);

			//Act
			manager.ChangerDeJoueur(joueur2);

			//Assert
			Assert.Equal(joueur2, manager.JoueurCourant);
		}

		[Fact]
		public void JoueurCourant_DevientJoueur1()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);
            JoueurManager manager = new JoueurManager(joueur1, joueur2);
			manager.ChangerDeJoueur(joueur2);

			//Act
			manager.ChangerDeJoueur(joueur1);

			//Assert
			Assert.Equal(joueur1, manager.JoueurCourant);
        }

		[Fact]
		public void BlockeAvcInventaireVide_ReturnTrue()
		{
            //Arrange
            Joueur joueur1 = new Humain("Gao", 1);
            Joueur joueur2 = new Humain("Retrox", 2);
            JoueurManager manager = new JoueurManager(joueur1, joueur2);
			Plateau plateau = new Plateau();
			joueur1.Pieces.Clear();//Vied L'inventairee

			//Act
			bool resultat = manager.EstBlocke(plateau);

			//Assert
			Assert.IsTrue(resultat);
        }

		[Fact]
		public void BlockeAvcInventaireVide_ReturnFalse()
		{
            //Arrange
            Joueur joueur1 = new Humain("Gao", 1);
            Joueur joueur2 = new Humain("Retrox", 2);
            JoueurManager manager = new JoueurManager(joueur1, joueur2);
            Plateau plateau = new Plateau();

            //Act
            bool resultat = manager.EstBlocke(plateau);

			//Assert
            Assert.IsFalse(resultat);
        }
    }
	*/
}
