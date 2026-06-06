using BlokusLibrary;
using Persistance;

namespace BlokusDuo
{
    public partial class AppShell : Shell
    {
        /// <summary>
        /// Liste des <see cref="GameHistory"/> dont l'application se sert pour l'historique et les parties continuées.
        /// </summary>
        public List<GameHistory> Historique { get; private set; }
        /// <summary>
        /// Chargement de l'historique.
        /// </summary>
        private readonly Chargement _chargement = new Chargement();
        /// <summary>
        /// Chargement du Stub.
        /// </summary>
        private readonly ChargementStub _stub = new ChargementStub();
        /// <summary>
        /// Sauvegarde des nouvelles parties.
        /// </summary>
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

        /// <summary>
        /// Ajoute une partie dans l'historique puis dans la persistance.
        /// </summary>
        /// <param name="partie"><see cref="GameHistory"/> à rajouter dans l'historique.</param>
        public void AjouterPartie(GameHistory partie)
        {
            Historique.Reverse();
            Historique.Add(partie);
            Historique.Reverse();
            _save.SaveHistory(partie);
        }

        /// <summary>
        /// Supprime une partie dans l'historique puis dans la persistance.
        /// </summary>
        /// <param name="partie"><see cref="GameHistory"/> à supprimer de l'historique.</param>
        public void SupprimerPartie(GameHistory partie)
        {
            Historique.Remove(partie);
            _save.SaveAllHistory(Historique);
        }
    }
}
