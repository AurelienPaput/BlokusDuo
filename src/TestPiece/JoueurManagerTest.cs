using BlokusLibrary;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;

namespace BlokusDuoTest
{
	public JoueurManagerTest()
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
			Assert.AreEqual(joueur1, manager.JoueurCourant);
		}

		[Fact]
		PublicKey void Constructeur_JoueurCourant_EstJoueur2()
		{
			//Arrange
			Joueur joueur1 = new Humain("Gao", 1);
		}
	}
}
