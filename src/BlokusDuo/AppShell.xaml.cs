using BlokusLibrary;
using Persistance;

namespace BlokusDuo
{
    public partial class AppShell : Shell
    {
        public List<GameHistory> Historique { get; private set; }
        private readonly Chargement chargement = new Chargement();
        private readonly Save save = new Save();
        public AppShell()
        {
            InitializeComponent();
            Historique = chargement.ChargementGameHistory();
            Historique.Reverse();
        }

        public void AjouterPartie(GameHistory partie)
        {
            Historique.Reverse();
            Historique.Add(partie);
            Historique.Reverse();
            save.SaveHistory(partie);
        }

        public void SupprimerPartie(GameHistory partie)
        {
            Historique.Remove(partie);
            save.DeleteGame(partie);
        }

    }
}
