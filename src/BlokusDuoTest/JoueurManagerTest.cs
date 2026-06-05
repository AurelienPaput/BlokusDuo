using BlokusLibrary;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;

namespace BlokusDuoTest
{
    public class JoueurManagerTest()
	{
        /// <summary>
        /// Teste si le <see cref="Joueur"/> JoueurCourant est le Joueur1.
        /// </summary>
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

        /// <summary>
        /// Teste si le <see cref="Joueur"/> JoueurCourant est le Joueur2.
        /// </summary>
        [Fact]
		public void Constructeur_JoueurCourant_EstJoueur2()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);

			//Act
			JoueurManager manager = new JoueurManager(joueur2, joueur1);

			//Assert
			Assert.Equal(joueur2, manager.JoueurCourant);
		}

        /// <summary>
        /// Teste si le <see cref="Joueur"/> JoueurCourant devient le Joueur2.
        /// </summary>
        [Fact]
		public void JoueurCourant_DevientJoueur2()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);
			JoueurManager manager = new JoueurManager(joueur1, joueur2);

			//Act
			manager.ChangerDeJoueur();

			//Assert
			Assert.Equal(joueur2, manager.JoueurCourant);
		}

        /// <summary>
        /// Teste si le <see cref="Joueur"/> JoueurCourant devient le Joueur1.
        /// </summary>
        [Fact]
		public void JoueurCourant_DevientJoueur1()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
			Joueur joueur2 = new Humain("Retrox", 2);
            JoueurManager manager = new JoueurManager(joueur1, joueur2);
			manager.ChangerDeJoueur();

			//Act
			manager.ChangerDeJoueur();

			//Assert
			Assert.Equal(joueur1, manager.JoueurCourant);
        }

		/*[Fact]
		public void BlockeAvcInventaireVide_ReturnTrue()
		{
            //Arrange
            Joueur joueur1 = new Humain("Gao", 1);
            Joueur joueur2 = new Humain("Retrox", 2);
            JoueurManager manager = new JoueurManager(joueur1, joueur2);
			Plateau plateau = new Plateau();
			joueur1.Inventaire.Clear();//Vide L'inventairee

			//Act
			bool resultat = manager.EstBlocke(plateau);

			//Assert
			Assert.True(resultat);
        }*/

		/// <summary>
		/// Vérifie si EstBlocke fonctionnement avec un InventaireVide.
		/// </summary>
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
            Assert.False(resultat);
        }
    }
}
