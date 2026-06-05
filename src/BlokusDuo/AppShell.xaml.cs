using BlokusLibrary;
using Persistance;

namespace BlokusDuo
{
    public partial class AppShell : Shell
    {
        public List<GameHistory> Historique { get; private set; }
        private readonly ChargementStub chargement = new ChargementStub();
        private readonly Save save = new Save();
        public AppShell()
        {
            InitializeComponent();
            Historique = chargement.ChargementGameHistory();
            Historique.Reverse();
        }

        public void AjouterPartie(GameHistory partie)
        {
            Historique.Add(partie);
            save.SaveHistory(partie);
        }

        public void SupprimerPartie(GameHistory partie)
        {
            Historique.Remove(partie);
            save.DeleteGame(partie);
        }

    }
}
