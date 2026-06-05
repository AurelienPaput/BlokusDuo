using BlokusLibrary;
using Persistance;

namespace BlokusDuo
{
    public partial class AppShell : Shell
    {
        public List<GameHistory> Historique { get; private set; }
        private readonly Chargement _chargement = new Chargement();
        private readonly ChargementStub _stub = new ChargementStub();
        private readonly Save _save = new Save();
        public AppShell()
        {
            InitializeComponent();
            Historique = _chargement.ChargementGameHistory();
            if (Historique.Count == 0)
            {
                Historique = _stub.ChargementGameHistory();
            }
            Historique.Reverse();
        }

        public void AjouterPartie(GameHistory partie)
        {
            Historique.Reverse();
            Historique.Add(partie);
            Historique.Reverse();
            _save.SaveHistory(partie);
        }

        public void SupprimerPartie(GameHistory partie)
        {
            Historique.Remove(partie);
            _save.DeleteGame(partie);
        }

    }
}
