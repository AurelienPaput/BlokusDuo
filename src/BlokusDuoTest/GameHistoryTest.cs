using System;
using System.Collections.Generic;
using System.Text;
using BlokusLibrary;

namespace BlokusDuoTest
{
    public class GameHistoryTests
    {
        [Fact]
        public void GameHistory_Constructeur_DureeCorrectementStockee()
        {
            // Arrange
            TimeSpan duree = new TimeSpan(0, 12, 34);
            Plateau plateau = new Plateau();
            Joueur joueur1 = new Humain("Alice", 1);
            Joueur joueur2 = new Humain("Bob", 2);

            // Act
            GameHistory historique = new GameHistory(duree, plateau, joueur1, joueur2);

            // Assert
            Assert.Equal(duree, historique.Duree);
        }

        [Fact]
        public void GameHistory_Constructeur_StockeCorrectementLePlateau()
        {
            // Arrange
            TimeSpan duree = new TimeSpan(0, 5, 0);
            Plateau plateau = new Plateau();
            Joueur joueur1 = new Humain("Alice", 1);
            Joueur joueur2 = new Humain("Bob", 2);

            // Act
            GameHistory historique = new GameHistory(duree, plateau, joueur1, joueur2);

            // Assert
            Assert.Equal(plateau, historique.plateau);
        }

        [Fact]
        public void GameHistory_Constructeur_StockeCorrectementLesJoueurs()
        {
            // Arrange
            TimeSpan duree = new TimeSpan(0, 8, 0);
            Plateau plateau = new Plateau();
            Joueur joueur1 = new Humain("Alice", 1);
            Joueur joueur2 = new Humain("Bob", 2);

            // Act
            GameHistory historique = new GameHistory(duree, plateau, joueur1, joueur2);

            // Assert
            Assert.Equal(joueur1, historique.Joueur1);
            Assert.Equal(joueur2, historique.Joueur2);
        }

        [Fact]
        public void GameHistory_Constructeur_DureeZeroEstValide()
        {
            // Arrange
            TimeSpan duree = TimeSpan.Zero;
            Plateau plateau = new Plateau();
            Joueur joueur1 = new Humain(1);
            Joueur joueur2 = new Humain(2);

            // Act
            GameHistory historique = new GameHistory(duree, plateau, joueur1, joueur2);

            // Assert
            Assert.Equal(TimeSpan.Zero, historique.Duree);
        }

        [Fact]
        public void GameHistory_Constructeur_FonctionneAvecBot()
        {
            // Arrange
            TimeSpan duree = new TimeSpan(0, 3, 0);
            Plateau plateau = new Plateau();
            Joueur joueur1 = new Humain("Alice", 1);
            Joueur joueur2 = new Bot(2);

            // Act
            GameHistory historique = new GameHistory(duree, plateau, joueur1, joueur2);

            // Assert
            Assert.Equal(joueur1, historique.Joueur1);
            Assert.Equal(joueur2, historique.Joueur2);
        }

    }
}