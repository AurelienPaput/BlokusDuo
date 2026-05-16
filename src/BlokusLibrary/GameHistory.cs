using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// Structure qui retient les informations importantes d'une partie.
    /// </summary>
    public struct GameHistory
    {
        /// <summary>
        /// Durée d'une partie de BlokusDUO.
        /// </summary>
        public DateTime Duree {  get; private init; }
        private readonly DateTime _duree;

        /// <summary>
        /// État final du <see cref="Plateau"/> à la fin de la partie.
        /// </summary>
        public Plateau plateau { get; private init; }
        private readonly Plateau _plateau;

        /// <summary>
        /// Un des deux <see cref="Joueur"/> de la partie enregistrée.
        /// </summary>
        public Joueur Joueur1 { get; private init; }
        private readonly Joueur _joueur1;

        /// <summary>
        /// Un des deux <see cref="Joueur"/> de la partie enregistrée.
        /// </summary>
        public Joueur Joueur2 { get; private init; }
        private readonly Joueur _joueur2;

        /// <summary>
        /// Constructeur d'un historique de partie.
        /// </summary>
        /// <param name="duree">Durée finale de la partie.</param>
        /// <param name="plateau">État final du plateau lors de la partie.</param>
        /// <param name="joueur1">Un des deux <see cref="Joueur"/> de la partie enregistrée.</param>
        /// <param name="joueur2">Un des deux <see cref="Joueur"/> de la partie enregistrée.</param>
        public GameHistory(DateTime duree, Plateau plateau, Joueur joueur1, Joueur joueur2)
        {
            _duree = duree;
            _plateau = plateau;
            _joueur1 = joueur1;
            _joueur2 = joueur2;

            Duree=_duree;
            this.plateau = _plateau;
            Joueur1 = _joueur1;
            Joueur2 = _joueur2;
        }
    }
}
